using CTFAK.FileReaders;
using CTFAK.Memory;
using CTFAK.MFA;
using CTFAK.Utils;

namespace CTFAK.EXE
{
	public class MFAFileReader : IFileReader
	{
		public string Name => "MFA";

		public MFAData Data;

		public void LoadGame(string gamePath)
		{
			CTFAKCore.currentReader = this;

			var reader = new ByteReader(gamePath, System.IO.FileMode.Open);

			Settings.isMFA = true;

			Data = new MFAData();
			Data.Read(reader);

			Settings.isMFA = false;
		}

		public void PatchMethods()
		{
			Settings.gameType = Settings.GameType.NORMAL;
		}
	}
}
