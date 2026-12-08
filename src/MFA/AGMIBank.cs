using CTFAK.CCN.Chunks;
using CTFAK.Core.CCN.Chunks.Banks.ImageBank;
using CTFAK.Memory;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using static CTFAK.CTFAKCore;

namespace CTFAK.MMFParser.MFA.Loaders
{
	public class AGMIBank : ChunkLoader
	{
		private int _paletteEntries;
		public Dictionary<int, FusionImage> Items = [];
		public List<Color> Palette = new Color[256].ToList();
		public event SaveHandler OnImageLoaded;

		public override void Read(ByteReader reader)
		{
			reader.ReadInt32();
			reader.ReadInt16();

			_paletteEntries = reader.ReadInt16();
			Palette = [];
			for (var i = 0; i < _paletteEntries; i++) Palette.Add(reader.ReadColor());

			var count = reader.ReadInt32();
			for (var i = 0; i < count; i++)
			{
				var item = new FusionImage();
				item.IsMFA = true;
				item.Read(reader);
				OnImageLoaded?.Invoke(i, count);
				Items.TryAdd(item.Handle, item);
			}

			foreach (var task in ImageBank.imageReadingTasks) task.Wait();
			ImageBank.imageReadingTasks.Clear();
		}
	}
}
