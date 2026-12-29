import { test } from 'node:test'
import assert from 'node:assert/strict'
import { dora, median, space } from './metrics.mjs'

const releases = [
  { tag: 'v0.1.0', date: '2027-01-04T12:00Z', commits: ['2027-01-04T10:00Z', '2027-01-04T08:00Z'] },
  { tag: 'v0.2.0', date: '2027-01-05T12:00Z', commits: ['2027-01-05T06:00Z'] },
  { tag: 'v0.2.1', date: '2027-01-05T15:00Z', commits: ['2027-01-05T14:00Z'] },
  { tag: 'v0.3.0', date: '2027-01-07T12:00Z', commits: [] },
]
const incidents = [{ release: 'v0.2.0', opened: '2027-01-05T13:00Z', fixedBy: 'v0.2.1' }]

test('la médiane résiste aux valeurs extrêmes', () => {
  assert.equal(median([1, 2, 100]), 2)
  assert.equal(median([1, 3]), 2)
  assert.equal(median([]), null)
})

test('les cinq métriques DORA', () => {
  assert.deepEqual(dora({ releases, incidents }), {
    leadTimeHours: 3,
    releasesPerDay: 1,
    recoveryHours: 2,
    failRate: 0.25,
    reworkRate: 0.25,
  })
})

test('un incident encore ouvert compte comme un échec, pas comme une réparation', () => {
  const result = dora({ releases, incidents: [{ release: 'v0.3.0', opened: '2027-01-07T13:00Z', fixedBy: null }] })
  assert.equal(result.failRate, 0.25)
  assert.equal(result.reworkRate, 0)
  assert.equal(result.recoveryHours, null)
})

test('sans donnée, on ne sait pas : ce n\'est pas zéro', () => {
  assert.deepEqual(Object.values(dora({ releases: [], incidents: [] })), [null, null, null, null, null])
  assert.deepEqual(Object.values(space({ survey: [], reviews: [], pipelines: [] })), [null, null, null, null])
})

test('SPACE garde la réponse la plus basse, que la médiane cacherait', () => {
  const result = space({
    survey: [{ answers: [1, 1, 1] }, { answers: [4, 4, 1] }],
    reviews: [{ opened: '2027-01-04T10:00Z', reviewed: '2027-01-04T11:30Z' }],
    pipelines: [{ started: '2027-01-04T10:00Z', finished: '2027-01-04T10:04Z' }],
  })
  assert.equal(result.satisfaction, 4)
  assert.equal(result.lowest, 1)
  assert.equal(result.firstReviewHours, 1.5)
  assert.ok(Math.abs(result.pipelineMinutes - 4) < 1e-9)
})
