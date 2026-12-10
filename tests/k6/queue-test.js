import { check, sleep } from 'k6';
import { Trend } from 'k6/metrics';
import { createSession, isOk, createTask, uploadDocument, addQuestion, startTask, getTaskStatus, sampleQuestion } from './common.js';

const documentFile = open('./data/requirements.md', 'b');
const pollIntervalSeconds = 5;
const maxWaitSeconds = 900;

const timeToDone = new Trend('time_to_done', true);

export const options = {
    scenarios: {
        queue: {
            executor: 'per-vu-iterations',
            vus: Number(__ENV.TASKS || 1),
            iterations: 1,
            maxDuration: '20m',
        },
    },
    thresholds: {
        checks: ['rate==1'],
        http_req_failed: ['rate==0'],
    },
    summaryTrendStats: ['avg', 'med', 'p(90)', 'p(95)', 'p(99)', 'min', 'max'],
};

export function setup() {
    return createSession();
}

export default function (session) {
    const createRes = createTask(session);
    if (!isOk(createRes, 'task created')) {
        return;
    }
    const taskId = createRes.json('taskId');

    if (!isOk(uploadDocument(session, taskId, documentFile), 'file uploaded')) {
        return;
    }
    if (!isOk(addQuestion(session, taskId, sampleQuestion), 'questions added')) {
        return;
    }
    if (!isOk(startTask(session, taskId, '.xlsx'), 'task started')) {
        return;
    }

    const startedAt = Date.now();
    let status = '';
    while ((Date.now() - startedAt) / 1000 < maxWaitSeconds) {
        sleep(pollIntervalSeconds);
        const statusRes = getTaskStatus(session, taskId);
        if (!isOk(statusRes, 'status received')) {
            return;
        }
        status = statusRes.json('status');
        if (status === 'Done' || status === 'Failed') {
            break;
        }
    }

    timeToDone.add(Date.now() - startedAt);
    check(status, { 'task done': (s) => s === 'Done' });
    console.log(`${taskId} ${status} ${Math.round((Date.now() - startedAt) / 1000)}s`);
}