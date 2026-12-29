// Interroge GitHub, calcule, et écrit data.js pour index.html
// GITHUB_REPOSITORY=organisation/depot GITHUB_TOKEN=... node collect.mjs
import { readFile, writeFile } from 'node:fs/promises'
import { dora, space } from './metrics.mjs'

const here = file => new URL(file, import.meta.url)
const json = async file => JSON.parse(await readFile(here(file), 'utf8'))

async function github(path) {
  const response = await fetch(`https://api.github.com/repos/${process.env.GITHUB_REPOSITORY}/${path}`, {
    headers: { authorization: `Bearer ${process.env.GITHUB_TOKEN}`, accept: 'application/vnd.github+json' },
  })
  if (!response.ok) throw new Error(`${path} : ${response.status}`)
  return response.json()
}

async function fromGitHub() {
  const published = (await github('releases?per_page=100')).filter(r => !r.draft)
    .sort((a, b) => a.published_at.localeCompare(b.published_at))
  const releases = []
  for (const [i, release] of published.entries()) {
    // La première release contient tout l'historique du parc : elle ne dit rien de notre délai
    const commits = i === 0 ? [] : (await github(`compare/${published[i - 1].tag_name}...${release.tag_name}`)).commits
    releases.push({ tag: release.tag_name, date: release.published_at, commits: commits.map(c => c.commit.author.date) })
  }

  // Convention : une issue « incident » cite dans son titre la release fautive, et se ferme quand la suivante répare
  const issues = await github('issues?labels=incident&state=all&per_page=100')
  const incidents = issues.map(issue => ({
    release: issue.title.match(/v\d+\.\d+\.\d+/)?.[0],
    opened: issue.created_at,
    fixedBy: issue.closed_at ? releases.filter(r => r.date <= issue.closed_at && r.date > issue.created_at).at(-1)?.tag ?? null : null,
  })).filter(i => i.release)

  const reviews = []
  for (const pull of await github('pulls?state=closed&per_page=30')) {
    const first = (await github(`pulls/${pull.number}/reviews`))[0]
    if (first) reviews.push({ opened: pull.created_at, reviewed: first.submitted_at })
  }
  const { workflow_runs } = await github('actions/workflows/ci.yml/runs?status=success&per_page=30')
  const pipelines = workflow_runs.map(r => ({ started: r.run_started_at, finished: r.updated_at }))

  return { releases, incidents, reviews, pipelines, survey: await json('sondage.json') }
}

const example = process.argv.includes('--exemple')
const source = example ? await json('exemple.json') : await fromGitHub()
const data = { example, date: example ? source.date : new Date().toISOString(), releases: source.releases, incidents: source.incidents,
  dora: dora(source), space: space(source), code: await json('code.json') }
await writeFile(here('data.js'), `window.data = ${JSON.stringify(data, null, 2)}\n`)
console.log(data.dora, data.space)
