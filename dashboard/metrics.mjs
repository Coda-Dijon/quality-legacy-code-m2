// Des fonctions pures : des données en entrée, un chiffre en sortie
const HOUR = 3_600_000
const hours = (from, to) => (new Date(to) - new Date(from)) / HOUR

export function median(values) {
  if (values.length === 0) return null
  const sorted = [...values].sort((a, b) => a - b)
  const middle = Math.floor(sorted.length / 2)
  return sorted.length % 2 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2
}

// Sans déploiement, une release en tient lieu : c'est une approximation
export function dora({ releases, incidents }) {
  const failed = new Set(incidents.map(i => i.release))
  const repairs = new Set(incidents.map(i => i.fixedBy).filter(Boolean))
  const dateOf = tag => releases.find(r => r.tag === tag)?.date
  const days = releases.length > 1 ? hours(releases[0].date, releases.at(-1).date) / 24 : null
  const share = tags => releases.length ? releases.filter(r => tags.has(r.tag)).length / releases.length : null

  return {
    leadTimeHours: median(releases.flatMap(r => r.commits.map(c => hours(c, r.date)))),
    releasesPerDay: days ? (releases.length - 1) / days : null,
    recoveryHours: median(incidents.filter(i => dateOf(i.fixedBy)).map(i => hours(i.opened, dateOf(i.fixedBy)))),
    failRate: share(failed),
    reworkRate: share(repairs),
  }
}

// Trois dimensions sur cinq. Jamais de nom : on mesure un système, pas des personnes
export function space({ survey, reviews, pipelines }) {
  const answers = survey.at(-1)?.answers ?? []
  return {
    satisfaction: median(answers),
    lowest: answers.length ? Math.min(...answers) : null,
    firstReviewHours: median(reviews.map(r => hours(r.opened, r.reviewed))),
    pipelineMinutes: median(pipelines.map(p => hours(p.started, p.finished) * 60)),
  }
}
