using CTFAK.CCN.Chunks;
using CTFAK.Memory;

namespace CTFAK.MFA
{
	public class MFAObjectInstance : ChunkLoader
	{
		public int X;
		public int Y;
		public uint Layer;
		public int Handle;
		public short Flags;
		public short Instance;
		public uint ParentType;
		public uint ParentHandle;
		public uint ItemHandle;

		public override void Read(ByteReader reader)
		{
			X = reader.ReadInt32();
			Y = reader.ReadInt32();
			Layer = reader.ReadUInt32();
			Handle = reader.ReadInt32();
			Flags = reader.ReadInt16();
			Instance = reader.ReadInt16();
			ParentType = reader.ReadUInt32();
			ItemHandle = reader.ReadUInt32();
			ParentHandle = (uint)reader.ReadInt32();
		}
	}
}
