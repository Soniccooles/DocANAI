import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend } from 'k6/metrics';

const baseUrl = 'http://localhost:8080/api/v1';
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
    summaryTrendStats: ['avg', 'med', 'p(90)', 'p(95)', 'p(99)', 'min', 'max'],
};

export function setup() {
    const username = `k6_user_${Math.floor(Math.random() * 1000000)}`;
    const password = 'TemporaryPassword123!';
    const jsonHeaders = { 'Content-Type': 'application/json' };

    http.post(`${baseUrl}/auth/register`, JSON.stringify({ username, password }), { headers: jsonHeaders });
    const loginRes = http.post(`${baseUrl}/auth/login`, JSON.stringify({ username, password }), { headers: jsonHeaders });
    const token = loginRes.json('accessToken');

    const modelsRes = http.get(`${baseUrl}/ai-models`, {
        headers: { Authorization: `Bearer ${token}` },
    });
    const modelId = modelsRes.json('0.id');

    return { token, modelId };
}

export default function (data) {
    const authHeaders = { Authorization: `Bearer ${data.token}` };
    const jsonHeaders = { ...authHeaders, 'Content-Type': 'application/json' };

    const createRes = http.post(
        `${baseUrl}/tasks`,
        JSON.stringify({ modelId: data.modelId, priorityLevel: 'normal' }),
        { headers: jsonHeaders },
    );
    const taskId = createRes.json('taskId');

    http.post(
        `${baseUrl}/filestorage/upload?taskId=${taskId}&isQuestionFile=false`,
        { file: http.file(documentFile, 'requirements.md', 'text/markdown') },
        { headers: authHeaders, tags: { name: 'upload' } },
    );

    http.post(
        `${baseUrl}/tasks/${taskId}/questions/manual`,
        JSON.stringify({ questions: [{ questionNumber: 1, text: 'Какие роли пользователей предусмотрены в системе?' }] }),
        { headers: jsonHeaders, tags: { name: 'add_questions' } },
    );

    const startRes = http.post(`${baseUrl}/tasks/${taskId}/start?reportFormat=.xlsx`, null, {
        headers: authHeaders,
        tags: { name: 'start' },
    });
    if (!check(startRes, { 'task started': (r) => r.status === 200 })) {
        return;
    }

    const startedAt = Date.now();
    let status = '';
    while ((Date.now() - startedAt) / 1000 < maxWaitSeconds) {
        sleep(pollIntervalSeconds);
        const statusRes = http.get(`${baseUrl}/tasks/${taskId}/status`, {
            headers: authHeaders,
            tags: { name: 'status' },
        });
        status = statusRes.json('status');
        if (status === 'Done' || status === 'Failed') {
            break;
        }
    }

    timeToDone.add(Date.now() - startedAt);
    check(status, { 'task done': (s) => s === 'Done' });
    console.log(`${taskId} ${status} ${Math.round((Date.now() - startedAt) / 1000)}s`);
}