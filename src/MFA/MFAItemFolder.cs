using CTFAK.CCN.Chunks;
using CTFAK.Memory;
using System.Collections.Generic;

namespace CTFAK.MFA
{
	public class MFAItemFolder : ChunkLoader
	{
		public List<uint> Items = [];
		public string Name;
		public uint UnkHeader;
		public bool isSimple;

		public override void Read(ByteReader reader)
		{
			Items = [];

			UnkHeader = reader.ReadUInt32();
			if (UnkHeader == 0x70000004)
			{
				isSimple = false;
				Name = reader.AutoReadUnicode();
				var count = reader.ReadUInt32();
				for (int i = 0; i < count; i++)
				{
					Items.Add(reader.ReadUInt32());
				}
			}
			else
			{
				isSimple = true;
				Name = null;
				Items.Add(reader.ReadUInt32());
			}
		}
	}
}
