import http from 'k6/http';
import { check } from 'k6';

export const baseUrl = 'http://localhost:8080/api/v1';
export const sampleQuestion = 'Какие роли пользователей предусмотрены в системе?';

export function createSession() {
    const username = `k6_user_${Math.floor(Math.random() * 1000000)}`;
    const password = 'TemporaryPassword123!';
    const params = { headers: { 'Content-Type': 'application/json' } };

    http.post(`${baseUrl}/auth/register`, JSON.stringify({ username, password }), params);
    const loginRes = http.post(`${baseUrl}/auth/login`, JSON.stringify({ username, password }), params);
    if (!isOk(loginRes, 'logged in')) {
        throw new Error(`Login failed: ${loginRes.status}`);
    }
    const token = loginRes.json('accessToken');

    const modelsRes = getModels({ token });
    if (!isOk(modelsRes, 'models received')) {
        throw new Error(`Models request failed: ${modelsRes.status}`);
    }

    return { token, modelId: modelsRes.json('0.id') };
}

function authParams(session, name) {
    return { headers: { Authorization: `Bearer ${session.token}` }, tags: { name } };
}

function jsonParams(session, name) {
    const params = authParams(session, name);
    params.headers['Content-Type'] = 'application/json';
    return params;
}

export function isOk(res, name) {
    return check(res, { [name]: (r) => r.status === 200 });
}

export function createTask(session) {
    return http.post(
        `${baseUrl}/tasks`,
        JSON.stringify({ modelId: session.modelId, priorityLevel: 'normal' }),
        jsonParams(session, 'create_task'),
    );
}

export function uploadDocument(session, taskId, file) {
    return http.post(
        `${baseUrl}/filestorage/upload?taskId=${taskId}&isQuestionFile=false`,
        { file: http.file(file, 'requirements.md', 'text/markdown') },
        authParams(session, 'upload'),
    );
}

export function addQuestion(session, taskId, text) {
    return http.post(
        `${baseUrl}/tasks/${taskId}/questions/manual`,
        JSON.stringify({ questions: [{ questionNumber: 1, text }] }),
        jsonParams(session, 'add_questions'),
    );
}

export function startTask(session, taskId, reportFormat) {
    return http.post(`${baseUrl}/tasks/${taskId}/start?reportFormat=${reportFormat}`, null, authParams(session, 'start'));
}

export function getTaskStatus(session, taskId) {
    return http.get(`${baseUrl}/tasks/${taskId}/status`, authParams(session, 'status'));
}

export function getModels(session) {
    return http.get(`${baseUrl}/ai-models?includeUnavailable=false`, authParams(session, 'ai_models'));
}