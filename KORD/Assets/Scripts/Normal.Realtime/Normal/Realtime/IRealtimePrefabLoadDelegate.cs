using UnityEngine;

namespace Normal.Realtime
{
	public interface IRealtimePrefabLoadDelegate
	{
		GameObject LoadRealtimePrefab(RealtimePrefabMetadata prefabMetadata);
	}
}
