using CTFAK.CCN.Chunks;
using CTFAK.Memory;

namespace CTFAK.MFA
{
	public class MFAEvents : ChunkLoader
	{
		public override void Read(ByteReader reader)
		{
			reader.Skip(reader.ReadUInt32());
		}
	}
}
