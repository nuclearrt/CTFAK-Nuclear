using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class TwoShorts : ParameterCommon
	{
		public short Value1;
		public short Value2;

		public override void Read(ByteReader reader)
		{
			Value1 = reader.ReadInt16();
			Value2 = reader.ReadInt16();
		}
	}
}
