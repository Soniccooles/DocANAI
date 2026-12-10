import { Trend } from 'k6/metrics';
import { createSession, isOk, createTask, uploadDocument, addQuestion, sampleQuestion } from './common.js';

const documentFile = open('./data/requirements.md', 'b');

const createTaskDuration = new Trend('create_task_duration', true);
const uploadDuration = new Trend('upload_duration', true);
const addQuestionsDuration = new Trend('add_questions_duration', true);

export const options = {
    vus: Number(__ENV.VUS || 1),
    duration: __ENV.DURATION || '30s',
    thresholds: {
        checks: ['rate>0.99'],
        http_req_failed: ['rate<0.01'],
    },
    summaryTrendStats: ['avg', 'med', 'p(90)', 'p(95)', 'p(99)', 'max'],
};

export function setup() {
    return createSession();
}

export default function (session) {
    const createRes = createTask(session);
    createTaskDuration.add(createRes.timings.duration);
    if (!isOk(createRes, 'task created')) {
        return;
    }
    const taskId = createRes.json('taskId');

    const uploadRes = uploadDocument(session, taskId, documentFile);
    uploadDuration.add(uploadRes.timings.duration);
    if (!isOk(uploadRes, 'file uploaded')) {
        return;
    }

    const questionsRes = addQuestion(session, taskId, sampleQuestion);
    addQuestionsDuration.add(questionsRes.timings.duration);
    isOk(questionsRes, 'questions added');
}