using CTFAK.Memory;

namespace CTFAK.MMFParser.EXE.Loaders.Events.Parameters
{
	public class Create : ParameterCommon
	{
		public int ObjectInstances;
		public int ObjectInfo;
		public Position Position;

		public override void Read(ByteReader reader)
		{
			Position = new Position();
			Position.Read(reader);
			ObjectInstances = reader.ReadUInt16();
			ObjectInfo = reader.ReadUInt16();
		}
	}
}
