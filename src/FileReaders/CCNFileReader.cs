using CTFAK.CCN;
using CTFAK.FileReaders;
using CTFAK.Memory;

namespace CTFAK.EXE
{
	public class CCNFileReader : IFileReader
	{
		public string Name => "CCN";

		public GameData Data;

		public void LoadGame(string gamePath)
		{
			CTFAKCore.currentReader = this;

			var reader = new ByteReader(gamePath, System.IO.FileMode.Open);

			if (reader.PeekInt32() == 2004318071)
				reader.Skip(32);

			Data = new GameData();
			Data.Read(reader);
		}

		public void PatchMethods() {}
	}
}
