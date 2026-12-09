import http from 'k6/http';
import { check } from 'k6';
import { Trend } from 'k6/metrics';

const baseUrl = 'http://localhost:8080/api/v1';
const documentFile = open('./data/requirements.md', 'b');

const createTaskDuration = new Trend('create_task_duration', true);
const uploadDuration = new Trend('upload_duration', true);
const addQuestionsDuration = new Trend('add_questions_duration', true);

export const options = {
    vus: Number(__ENV.VUS || 1),
    duration: __ENV.DURATION || '30s',
    summaryTrendStats: ['avg', 'med', 'p(90)', 'p(95)', 'p(99)', 'max'],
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
    createTaskDuration.add(createRes.timings.duration);
    if (!check(createRes, { 'task created': (r) => r.status === 200 })) {
        return;
    }
    const taskId = createRes.json('taskId');

    const uploadRes = http.post(
        `${baseUrl}/filestorage/upload?taskId=${taskId}&isQuestionFile=false`,
        { file: http.file(documentFile, 'requirements.md', 'text/markdown') },
        { headers: authHeaders, tags: { name: 'upload' } },
    );
    uploadDuration.add(uploadRes.timings.duration);
    check(uploadRes, { 'file uploaded': (r) => r.status === 200 });

    const questionsRes = http.post(
        `${baseUrl}/tasks/${taskId}/questions/manual`,
        JSON.stringify({ questions: [{ questionNumber: 1, text: 'Какие роли пользователей предусмотрены в системе?' }] }),
        { headers: jsonHeaders, tags: { name: 'add_questions' } },
    );
    addQuestionsDuration.add(questionsRes.timings.duration);
    check(questionsRes, { 'questions added': (r) => r.status === 200 });
}