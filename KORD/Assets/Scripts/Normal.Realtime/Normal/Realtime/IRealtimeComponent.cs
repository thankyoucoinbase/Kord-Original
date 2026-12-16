namespace Normal.Realtime
{
	public interface IRealtimeComponent
	{
		RealtimeView realtimeView { get; }

		Realtime realtime { get; }

		Room room { get; }

		int ownerIDSelf { get; }

		int ownerIDInHierarchy { get; }

		bool isUnownedSelf { get; }

		bool isUnownedInHierarchy { get; }

		bool isOwnedLocallySelf { get; }

		bool isOwnedLocallyInHierarchy { get; }

		bool isOwnedRemotelySelf { get; }

		bool isOwnedRemotelyInHierarchy { get; }

		bool preventOwnershipTakeover { get; set; }

		void RequestOwnership();

		void SetOwnership(int clientID);

		void ClearOwnership();
	}
}
