namespace CTFAK.FileReaders
{
	public interface IFileReader
	{
		string Name { get; }

		void LoadGame(string gamePath);
		void PatchMethods();
	}
}
