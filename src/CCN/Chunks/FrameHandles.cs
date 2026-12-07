using CTFAK.Memory;
using System.Collections.Generic;

namespace CTFAK.CCN.Chunks
{
	public class FrameHandles : ChunkLoader
	{
		public Dictionary<int, int> Items;

		public override void Read(ByteReader reader)
		{
			var len = reader.Size() / 2;
			Items = new Dictionary<int, int>();
			for (int i = 0; i < len; i++)
			{
				var handle = reader.ReadInt16();
				Items.Add(i, handle);
			}
		}
	}
}
