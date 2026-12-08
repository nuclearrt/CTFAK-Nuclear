using CTFAK.Memory;

namespace CTFAK.CCN.Chunks
{
	public class ExtData : ChunkLoader
	{
		public byte[] data;
		public string name;

		public override void Read(ByteReader reader)
		{
			var filename = reader.ReadAscii();
			var data = reader.ReadBytes();
		}
	}
}
