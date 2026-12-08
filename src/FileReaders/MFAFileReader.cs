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
			var reader = new ByteReader(gamePath, System.IO.FileMode.Open);
			Data = new MFAData();
			Settings.isMFA = true;
			Data.Read(reader);
			Settings.isMFA = false;
		}

		public void PatchMethods()
		{
			Settings.gameType = Settings.GameType.NORMAL;
		}
	}
}
