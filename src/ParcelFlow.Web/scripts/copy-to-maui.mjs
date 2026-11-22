import { cpSync, mkdirSync, rmSync } from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const webRoot = path.dirname(path.dirname(fileURLToPath(import.meta.url)))
const distDir = path.join(webRoot, 'dist')
const mauiWwwroot = path.resolve(webRoot, '../ParcelFlow.Maui/Resources/Raw/wwwroot')

rmSync(mauiWwwroot, { recursive: true, force: true })
mkdirSync(mauiWwwroot, { recursive: true })
cpSync(distDir, mauiWwwroot, { recursive: true })

console.log(`Copied ${distDir} -> ${mauiWwwroot}`)
