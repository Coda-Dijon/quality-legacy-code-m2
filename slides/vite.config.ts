import { defineConfig } from 'vite'

// Slidev encode son propre chemin dans index.html : avec un accent dans le nom
// d'un dossier parent, `slidev build` ne retrouve plus le fichier. On le décode.
export default defineConfig({
  plugins: [
    {
      name: 'chemins-avec-accents',
      enforce: 'pre',
      apply: 'build',
      resolveId(id, importer, options) {
        if (!id.includes('%'))
          return null
        return this.resolve(decodeURI(id), importer, { ...options, skipSelf: true })
      },
    },
  ],
})
