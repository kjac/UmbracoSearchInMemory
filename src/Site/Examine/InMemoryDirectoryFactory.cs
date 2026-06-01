using Examine.Lucene.Directories;
using Examine.Lucene.Providers;
using Lucene.Net.Store;
using Directory = Lucene.Net.Store.Directory;

namespace Site.Examine;

// Directory factory that creates RAM directories for configured indexes 
internal class InMemoryDirectoryFactory : DirectoryFactoryBase
{
    private RandomIdRAMDirectory? _randomIdRamDirectory;

    protected override Directory CreateDirectory(LuceneIndex luceneIndex, bool forceUnlock)
    {
        _randomIdRamDirectory = new RandomIdRAMDirectory();
        return _randomIdRamDirectory;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _randomIdRamDirectory?.Dispose();
    }

    // RAM directory with per-instance unique lock ID 
    private class RandomIdRAMDirectory : RAMDirectory
    {
        private readonly string _lockId = Guid.NewGuid().ToString();

        public override string GetLockID() => _lockId;
    }
}