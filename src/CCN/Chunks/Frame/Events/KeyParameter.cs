using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class KeyParameter : ParameterCommon
	{
		public ushort Key;

		public override void Read(ByteReader reader)
		{
			Key = reader.ReadUInt16();
		}
	}
}
