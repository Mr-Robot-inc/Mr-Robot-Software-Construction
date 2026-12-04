// Belastingtest CargoHub (k6) - draait via Docker, niks installeren.
// Instellingen via -e:  URL (volledige url), VUS (gelijktijdige gebruikers), N (totaal aantal requests), KEY (API-key, alleen v1)
import http from 'k6/http';
import { check } from 'k6';

export const options = {
  scenarios: {
    load: {
      executor: 'shared-iterations',
      vus: Number(__ENV.VUS || 1),
      iterations: Number(__ENV.N || 100),
      maxDuration: '2m',
    },
  },
  summaryTrendStats: ['avg', 'med', 'p(95)', 'max'],
};

export default function () {
  const headers = __ENV.KEY ? { API_KEY: __ENV.KEY } : {};
  const res = http.get(__ENV.URL, { headers, timeout: '30s' });
  check(res, { 'status is 200': (r) => r.status === 200 });
}
