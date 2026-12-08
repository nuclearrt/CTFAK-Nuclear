using System.Collections.Generic;
using CTFAK.Memory;

namespace CTFAK.CCN.Chunks
{
	public class GlobalValues : ChunkLoader
	{
		public List<object> Items = [];

		public override void Read(ByteReader reader)
		{
			try
			{
				var count = reader.ReadInt16();
				List<ByteReader> tempReaders = [];
				for (int i = 0; i < count; i++)
				{
					tempReaders.Add(new ByteReader(reader.ReadBytes(4)));
				}

				foreach (var glob in tempReaders)
				{
					var type = reader.ReadByte();
					if (type == 2)
					{
						Items.Add(glob.ReadSingle());
					}
					else if (type == 0)
					{
						Items.Add(glob.ReadInt32());
					}
				}
			}
			catch { }
		}
	}

	public class GlobalStrings : ChunkLoader
	{
		public List<string> Items = [];

		public override void Read(ByteReader reader)
		{
			try
			{
				var count = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					var str = reader.ReadWideString();
					Items.Add(str);
				}
			}
			catch { }
		}
	}
}
