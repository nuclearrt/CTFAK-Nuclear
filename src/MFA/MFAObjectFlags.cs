using CTFAK.CCN.Chunks;
using CTFAK.Memory;
using System;
using System.Collections.Generic;

namespace CTFAK.MFA
{
	public class MFAObjectFlags : ChunkLoader
	{
		public List<ObjectFlag> Items = new List<ObjectFlag>();

		public override void Read(ByteReader reader)
		{
			throw new NotImplementedException();
		}
	}

	public class ObjectFlag : ChunkLoader
	{
		public string Name = "";
		public bool Value;

		public override void Read(ByteReader reader)
		{
			throw new NotImplementedException();
		}
	}
}
