import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync } from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const webRoot = path.dirname(path.dirname(fileURLToPath(import.meta.url)))
const distDir = path.join(webRoot, 'dist')
const mauiWwwroot = path.resolve(webRoot, '../ParcelFlow.Maui/Resources/Raw/wwwroot')
const indexPath = path.join(distDir, 'index.html')

function fail(message) {
  console.error(`copy-to-maui: ${message}`)
  process.exit(1)
}

if (!existsSync(indexPath)) {
  fail(`missing ${indexPath}. Run "vite build --mode maui" first.`)
}

const indexHtml = readFileSync(indexPath, 'utf8')

// Maui HybridWebView + code-split routes require root-absolute asset URLs.
if (indexHtml.includes('src="./assets/') || indexHtml.includes('href="./assets/')) {
  fail(
    'dist/index.html still uses relative ./assets/ links. Maui mode must build with base "/" so lazy chunks work after SPA navigations.',
  )
}

if (!indexHtml.includes('src="/assets/') && !indexHtml.includes("src='/assets/")) {
  fail('dist/index.html has no /assets/ module script. HybridWebView packaging would break.')
}

const assetRefs = [...indexHtml.matchAll(/(?:src|href)="(\/assets\/[^"]+)"/g)].map((m) => m[1])
for (const ref of assetRefs) {
  const filePath = path.join(distDir, ref.replace(/^\//, ''))
  if (!existsSync(filePath)) {
    fail(`index.html references missing file: ${ref}`)
  }
}

const assetsDir = path.join(distDir, 'assets')
if (!existsSync(assetsDir) || !statSync(assetsDir).isDirectory()) {
  fail('dist/assets is missing.')
}

const assetCount = readdirSync(assetsDir).length
if (assetCount < 2) {
  fail(`dist/assets looks empty (${assetCount} files).`)
}

rmSync(mauiWwwroot, { recursive: true, force: true })
mkdirSync(mauiWwwroot, { recursive: true })
cpSync(distDir, mauiWwwroot, { recursive: true })

const mauiIndex = path.join(mauiWwwroot, 'index.html')
if (!existsSync(mauiIndex)) {
  fail(`copy failed — missing ${mauiIndex}`)
}

console.log(`Copied ${distDir} -> ${mauiWwwroot}`)
console.log(`HybridWebView assets: ${assetCount} files under wwwroot/assets (base=/)`)
