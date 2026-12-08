using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class FloatParam : ParameterCommon
	{
		public float Value;

		public override void Read(ByteReader reader)
		{
			Value = reader.ReadSingle();

		}
	}
}
