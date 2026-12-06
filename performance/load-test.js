import http from 'k6/http';
import { check, sleep } from 'k6';

// Target and limits come from the environment, so the same script works anywhere
const BASE_URL = __ENV.BASE_URL;
const P95_MS = Number(__ENV.P95_MS || 1000);

export const options = {
  stages: [
    { duration: '20s', target: 10 }, // ramp up to 10 virtual users
    { duration: '40s', target: 10 }, // hold
    { duration: '10s', target: 0 },  // ramp down
  ],
  thresholds: {
    http_req_failed: ['rate<0.01'],                 // fewer than 1% failed requests
    http_req_duration: [`p(95)<${P95_MS}`],         // 95% of requests faster than the limit
    checks: ['rate>0.99'],                          // more than 99% of checks pass
  },
};

export function setup() {
  if (!BASE_URL) {
    throw new Error('Set BASE_URL to the site to test');
  }
}

export default function () {
  // 1. Open the calculator page
  const page = http.get(`${BASE_URL}/`);
  check(page, {
    'home page is 200': (r) => r.status === 200,
    'home page shows the calculator': (r) => r.body.includes('BP Category Calculator'),
  });

  // 2. Read the anti-forgery token from the form
  const token = page.html().find('input[name=__RequestVerificationToken]').attr('value');
  check(token, { 'form has an anti-forgery token': (t) => !!t });

  // 3. Submit a reading and check the answer
  const result = http.post(`${BASE_URL}/`, {
    'BP.Systolic': '150',
    'BP.Diastolic': '85',
    '__RequestVerificationToken': token,
  });
  check(result, {
    'submit is 200': (r) => r.status === 200,
    'category is High Blood Pressure': (r) => r.body.includes('High Blood Pressure'),
  });

  sleep(1); // a real user pauses between actions
}