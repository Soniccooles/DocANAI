import { sleep } from 'k6';
import { createSession, isOk, getModels } from './common.js';

export const options = {
    stages: [
        { duration: '10s', target: 2000 },
        { duration: '20s', target: 2000 },
        { duration: '10s', target: 0 },
    ],
    thresholds: {
        http_req_duration: ['p(95)<500'],
        checks: ['rate>0.99'],
        http_req_failed: ['rate<0.01'],
    },
    summaryTrendStats: ['avg', 'med', 'p(90)', 'p(95)', 'p(99)', 'max'],
};

export function setup() {
    return createSession();
}

export default function (session) {
    isOk(getModels(session), 'models received');
    sleep(1);
}