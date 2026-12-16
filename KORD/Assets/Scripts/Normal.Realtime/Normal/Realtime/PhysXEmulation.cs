using UnityEngine;

namespace Normal.Realtime
{
	public class PhysXEmulation : MonoBehaviour
	{
		public static float SimulatePhysX(ref Vector3 position, ref Quaternion rotation, ref Vector3 linearVelocity, ref Vector3 angularVelocity, bool useGravity, Vector3 gravity, float linearDamping, float angularDamping, float maxLinearVelocity, float maxAngularVelocity, RigidbodyConstraints constraints, float deltaTime, float timeStep)
		{
			// Rebuilt from native code (token 0x0600037E, RVA 0x24EE9EC)
			float num;
			if (!(deltaTime >= timeStep)) {
				num = deltaTime;
			} else {
				var num2 = deltaTime;
				while (true) {
					global::Normal.Realtime.PhysXEmulation.SimulatePhysXTick(ref position, ref rotation, ref linearVelocity, ref angularVelocity, useGravity, gravity, linearDamping, angularDamping, maxLinearVelocity, maxAngularVelocity, constraints, timeStep);
					if (num2 - timeStep >= timeStep) {
						num2 -= timeStep;
						continue;
					}
					break;
				}
				num = num2 - timeStep;
			}
			return num;
		}

		private static void SimulatePhysXTick(ref Vector3 position, ref Quaternion rotation, ref Vector3 linearVelocity, ref Vector3 angularVelocity, bool useGravity, Vector3 gravity, float linearDamping, float angularDamping, float maxLinearVelocity, float maxAngularVelocity, RigidbodyConstraints constraints, float deltaTime)
		{
		}
	}
}
