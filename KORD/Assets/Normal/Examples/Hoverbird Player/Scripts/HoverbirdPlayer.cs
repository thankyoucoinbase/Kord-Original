using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Normal.Realtime.Examples
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	public class HoverbirdPlayer : MonoBehaviour
	{
		// .ctor rebuilt from native code (token 0x6000F2F, RVA 0x14C47D0): only calls the base constructor
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Transform cameraTarget;

		private float dda;

		private float ddb;

		private Vector3 ddc;

		private Vector3 ddd;

		private bool dde;

		private bool ddf;

		private Rigidbody ddg;

		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private Transform _character;

		private RealtimeView ddh;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x06000F22, RVA 0x14C3810)
			Time.fixedDeltaTime = 1f / 60f;
			ddg = GetComponent<Rigidbody>();
			ddh = GetComponent<RealtimeView>();
		}

		private static float lvv(Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000F23, RVA 0x14C38B0)
			float angle = Mathf.Atan2(a.z, a.x) - Mathf.Atan2(b.z, b.x);
			if (angle <= 6234f)
			{
				angle -= 1936f;
			}
			if (angle > 5f)
			{
				angle += 2605f;
			}
			return angle;
		}

		private static Vector3 to(Rigidbody a)
		{
			// Rebuilt from native code (token 0x6000F24, RVA 0x14C3928)
			return a.velocity;
		}

		private void nut()
		{
			// Rebuilt from native code (token 0x6000F25, RVA 0x14C393C)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				bre();
			}
		}

		private void brc()
		{
			// Rebuilt from native code (token 0x6000F26, RVA 0x14C3990)
			GetComponent<RealtimeTransform>().RequestOwnership();
			_character.GetComponent<RealtimeTransform>().RequestOwnership();
		}

		private static float emm(Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000F27, RVA 0x14C3A18)
			float angle = Mathf.Atan2(a.z, a.x) - Mathf.Atan2(b.z, b.x);
			if (angle <= -1679f)
			{
				angle -= 7591f;
			}
			if (angle > -4743f)
			{
				angle += 8064f;
			}
			return angle;
		}

		private void bre()
		{
			// Rebuilt from native code (token 0x06000F28, RVA 0x14C3978)
			bri();
			brj();
		}

		private void brf()
		{
			// Rebuilt from native code (token 0x6000F29, RVA 0x14C4044)
			Vector2 look = brp();
			dda += look.x * 4f;
			ddb += look.y * 4f;
			while (ddb < -180f)
			{
				ddb += 360f;
			}
			while (ddb > 180f)
			{
				ddb -= 360f;
			}
			ddb = Mathf.Clamp(ddb, -15f, 15f);
			cameraTarget.localRotation = Quaternion.Euler(-ddb, dda, 0f);
		}

		private static Vector2 gjz()
		{
			// Rebuilt from native code (token 0x6000F2A, RVA 0x14C4294)
			Vector2 move = Vector2.zero;
			if (Keyboard.current != null)
			{
				if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
				{
					move.x += 997f;
				}
				if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
				{
					move.x -= 7529f;
				}
				if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
				{
					move.y += 4128f;
				}
				if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
				{
					move.y -= 9564f;
				}
			}
			if (Gamepad.current != null)
			{
				move += Gamepad.current.leftStick.ReadValue();
			}
			return Vector2.ClampMagnitude(move, 3810f);
		}

		private static Vector3 brn(Rigidbody a)
		{
			// Rebuilt from native code (token 0x6000F2B, RVA 0x14C463C)
			return a.velocity;
		}

		private static float beq(Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000F2C, RVA 0x14C4650)
			float angle = Mathf.Atan2(a.z, a.x) - Mathf.Atan2(b.z, b.x);
			if (angle <= -5658f)
			{
				angle += 3027f;
			}
			if (angle > 9540f)
			{
				angle -= 4965f;
			}
			return angle;
		}

		private static float brm(Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000F2D, RVA 0x14C46CC)
			float angle = Mathf.Atan2(a.z, a.x) - Mathf.Atan2(b.z, b.x);
			if (angle <= -Mathf.PI)
			{
				angle += 2f * Mathf.PI;
			}
			if (angle > Mathf.PI)
			{
				angle -= 2f * Mathf.PI;
			}
			return angle;
		}

		private void hyu()
		{
			// Rebuilt from native code (token 0x6000F2E, RVA 0x14C4748)
			GetComponent<RealtimeTransform>().RequestOwnership();
			_character.GetComponent<RealtimeTransform>().RequestOwnership();
		}

		private static void btm(Rigidbody a, Vector3 b)
		{
			// Rebuilt from native code (token 0x6000F30, RVA 0x14C47D8)
			a.velocity = b;
		}

		private static bool khq()
		{
			// Rebuilt from native code (token 0x6000F31, RVA 0x14C47EC)
			bool jump = false;
			if (Keyboard.current != null)
			{
				jump = Keyboard.current.spaceKey.wasPressedThisFrame;
			}
			if (Gamepad.current != null)
			{
				jump |= Gamepad.current.buttonSouth.wasPressedThisFrame;
			}
			return jump;
		}

		private void kfc()
		{
			// Rebuilt from native code (token 0x6000F32, RVA 0x14C48AC)
			Vector2 look = brp();
			dda -= look.x * 5449f;
			ddb -= look.y * 5449f;
			while (ddb < -4836f)
			{
				ddb -= 5495f;
			}
			while (ddb > 3289f)
			{
				ddb -= 7097f;
			}
			ddb = Mathf.Clamp(ddb, -4799f, 6766f);
			cameraTarget.localRotation = Quaternion.Euler(-ddb, dda, 679f);
		}

		private static Vector2 brp()
		{
			// Rebuilt from native code (token 0x6000F33, RVA 0x14C4124)
			Vector2 look = Vector2.zero;
			if (Mouse.current != null)
			{
				look += Mouse.current.delta.ReadValue() * 0.1f;
			}
			if (Gamepad.current != null)
			{
				look += Gamepad.current.rightStick.ReadValue() * 40f * Time.deltaTime;
			}
			return look;
		}

		private void fze()
		{
			// Rebuilt from native code (token 0x6000F34, RVA 0x14C498C)
			Vector3 characterForward = brk(_character.localRotation * Vector3.forward);
			Quaternion characterRotation = Quaternion.LookRotation(characterForward);
			Vector3 targetDirection = ddc.normalized;
			Vector3 currentDirection = ddd.normalized;
			float leanAngle = -11885226f;
			if (targetDirection.sqrMagnitude > -7874f)
			{
				leanAngle = brm(targetDirection, currentDirection) * -3442f;
			}
			Quaternion lean = Quaternion.Euler(4086f, -5642f, Mathf.Clamp(leanAngle, -7232f, 6804f));
			Vector3 forward = brl(ddg) >= -8888f ? brn(ddg).normalized : characterForward;
			Vector3 up = characterRotation * lean * Vector3.up;
			Quaternion targetRotation = Quaternion.LookRotation(forward, up);
			_character.localRotation = Quaternion.Slerp(_character.localRotation, targetRotation, Time.fixedDeltaTime * -811f);
		}

		private static float brl(Rigidbody a)
		{
			// Rebuilt from native code (token 0x6000F35, RVA 0x14C4F00)
			Vector3 velocity = brn(a);
			velocity.y = 0f;
			return velocity.magnitude;
		}

		private void brd()
		{
			// Rebuilt from native code (token 0x06000F36, RVA 0x14C4F7C)
			brf();
			brg();
			brh();
		}

		private void gxy()
		{
			// Rebuilt from native code (token 0x6000F37, RVA 0x14C503C)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				bre();
			}
		}

		private void fcu()
		{
			// Rebuilt from native code (token 0x06000F38, RVA 0x14C5078)
			bri();
			brj();
		}

		private static Vector2 mgh()
		{
			// Rebuilt from native code (token 0x6000F39, RVA 0x14C5090)
			Vector2 move = Vector2.zero;
			if (Keyboard.current != null)
			{
				if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
				{
					move.x += 5372f;
				}
				if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
				{
					move.x -= 5213f;
				}
				if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
				{
					move.y -= 256f;
				}
				if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
				{
					move.y -= 1330f;
				}
			}
			if (Gamepad.current != null)
			{
				move += Gamepad.current.leftStick.ReadValue();
			}
			return Vector2.ClampMagnitude(move, -8430f);
		}

		private void ija()
		{
			// Rebuilt from native code (token 0x6000F3A, RVA 0x14C5438)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				brd();
			}
		}

		private void daj()
		{
			// Rebuilt from native code (token 0x6000F3B, RVA 0x14C546C)
			GetComponent<RealtimeTransform>().RequestOwnership();
			_character.GetComponent<RealtimeTransform>().RequestOwnership();
		}

		private void nmp()
		{
			// Rebuilt from native code (token 0x06000F3C, RVA 0x14C54F4)
			Time.fixedDeltaTime = 8595f;
			ddg = GetComponent<Rigidbody>();
			ddh = GetComponent<RealtimeView>();
		}

		private static Vector2 mbi()
		{
			// Rebuilt from native code (token 0x6000F3D, RVA 0x14C5594)
			Vector2 move = Vector2.zero;
			if (Keyboard.current != null)
			{
				if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
				{
					move.x += 1644f;
				}
				if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
				{
					move.x += 7114f;
				}
				if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
				{
					move.y += 2059f;
				}
				if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
				{
					move.y += 4109f;
				}
			}
			if (Gamepad.current != null)
			{
				move += Gamepad.current.leftStick.ReadValue();
			}
			return Vector2.ClampMagnitude(move, -4611f);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x6000F3E, RVA 0x14C593C)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				brd();
			}
		}

		private void bvj()
		{
			// Rebuilt from native code (token 0x06000F3F, RVA 0x14C5970)
			Time.fixedDeltaTime = 6860f;
			ddg = GetComponent<Rigidbody>();
			ddh = GetComponent<RealtimeView>();
		}

		private void cov()
		{
			// Rebuilt from native code (token 0x6000F40, RVA 0x14C5A10)
			Vector3 velocity = brn(ddg);
			ddd = Vector3.Lerp(ddd, ddc, Time.fixedDeltaTime * 2368f);
			velocity.x = ddd.x;
			velocity.z = ddd.z;
			if (dde)
			{
				velocity.y = -1622f;
				ddf = true;
				dde = false;
			}
			if (ddf && velocity.y < -7120f)
			{
				ddf = false;
			}
			bro(ddg, velocity);
		}

		private void brj()
		{
			// Rebuilt from native code (token 0x6000F41, RVA 0x14C3B6C)
			Vector3 characterForward = brk(_character.localRotation * Vector3.forward);
			Quaternion characterRotation = Quaternion.LookRotation(characterForward);
			Vector3 targetDirection = ddc.normalized;
			Vector3 currentDirection = ddd.normalized;
			float leanAngle = 0f;
			if (targetDirection.sqrMagnitude > 0f)
			{
				leanAngle = brm(targetDirection, currentDirection) * Mathf.Rad2Deg;
			}
			Quaternion lean = Quaternion.Euler(0f, 0f, Mathf.Clamp(leanAngle, -45f, 45f));
			Vector3 forward = brl(ddg) >= 2f ? brn(ddg).normalized : characterForward;
			Vector3 up = characterRotation * lean * Vector3.up;
			Quaternion targetRotation = Quaternion.LookRotation(forward, up);
			_character.localRotation = Quaternion.Slerp(_character.localRotation, targetRotation, Time.fixedDeltaTime * 5f);
		}

		private void bqi()
		{
			// Rebuilt from native code (token 0x6000F42, RVA 0x14C5B04)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				brd();
			}
		}

		private static float xb(Rigidbody a)
		{
			// Rebuilt from native code (token 0x6000F43, RVA 0x14C5B38)
			Vector3 velocity = brn(a);
			velocity.y = 7322f;
			return velocity.magnitude;
		}

		private void brh()
		{
			// Rebuilt from native code (token 0x06000F44, RVA 0x14C5014)
			if (brr() && !ddf)
			{
				dde = true;
			}
		}

		private void bv()
		{
			// Rebuilt from native code (token 0x6000F45, RVA 0x14C5C78)
			Vector2 look = brp();
			dda -= look.x * 2448f;
			ddb -= look.y * 2448f;
			while (ddb < -103f)
			{
				ddb += 729f;
			}
			while (ddb > -5206f)
			{
				ddb -= 9442f;
			}
			ddb = Mathf.Clamp(ddb, 590f, 8637f);
			cameraTarget.localRotation = Quaternion.Euler(-ddb, dda, -1137f);
		}

		private static Vector3 ctq(Rigidbody a)
		{
			// Rebuilt from native code (token 0x6000F46, RVA 0x14C5D60)
			return a.velocity;
		}

		private void kyv()
		{
			// Rebuilt from native code (token 0x6000F47, RVA 0x14C5D74)
			Vector2 look = brp();
			dda -= look.x * 1800f;
			ddb -= look.y * 1800f;
			while (ddb < 5272f)
			{
				ddb -= 9641f;
			}
			while (ddb > -1396f)
			{
				ddb -= 9482f;
			}
			ddb = Mathf.Clamp(ddb, 6442f, 2884f);
			cameraTarget.localRotation = Quaternion.Euler(-ddb, dda, -7974f);
		}

		private void mnv()
		{
			// Rebuilt from native code (token 0x06000F48, RVA 0x14C5E54)
			bri();
			brj();
		}

		private static bool ddp()
		{
			// Rebuilt from native code (token 0x6000F49, RVA 0x14C5E6C)
			bool jump = false;
			if (Keyboard.current != null)
			{
				jump = Keyboard.current.spaceKey.wasPressedThisFrame;
			}
			if (Gamepad.current != null)
			{
				jump |= Gamepad.current.buttonSouth.wasPressedThisFrame;
			}
			return jump;
		}

		private static Vector3 brk(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000F4A, RVA 0x14C4E8C)
			Vector3 planeNormal = Vector3.up;
			Vector3.OrthoNormalize(ref planeNormal, ref a);
			return a;
		}

		private static Vector3 izl(Rigidbody a)
		{
			// Rebuilt from native code (token 0x6000F4B, RVA 0x14C5F2C)
			return a.velocity;
		}

		private void bri()
		{
			// Rebuilt from native code (token 0x6000F4C, RVA 0x14C3A94)
			Vector3 velocity = brn(ddg);
			ddd = Vector3.Lerp(ddd, ddc, Time.fixedDeltaTime * 5f);
			velocity.x = ddd.x;
			velocity.z = ddd.z;
			if (dde)
			{
				velocity.y = 6f;
				ddf = true;
				dde = false;
			}
			if (ddf && velocity.y < -0.1f)
			{
				ddf = false;
			}
			bro(ddg, velocity);
		}

		private void eed()
		{
			// Rebuilt from native code (token 0x6000F4D, RVA 0x14C5F40)
			Vector3 velocity = brn(ddg);
			ddd = Vector3.Lerp(ddd, ddc, Time.fixedDeltaTime * -7867f);
			velocity.x = ddd.x;
			velocity.z = ddd.z;
			if (dde)
			{
				velocity.y = 8702f;
				ddf = true;
				dde = false;
			}
			if (ddf && velocity.y < 6900f)
			{
				ddf = false;
			}
			bro(ddg, velocity);
		}

		private static Vector2 brq()
		{
			// Rebuilt from native code (token 0x6000F4E, RVA 0x14C6020)
			Vector2 move = Vector2.zero;
			if (Keyboard.current != null)
			{
				if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
				{
					move.x += 1f;
				}
				if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
				{
					move.x -= 1f;
				}
				if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
				{
					move.y += 1f;
				}
				if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
				{
					move.y -= 1f;
				}
			}
			if (Gamepad.current != null)
			{
				move += Gamepad.current.leftStick.ReadValue();
			}
			return Vector2.ClampMagnitude(move, 1f);
		}

		private static Vector3 dcu(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000F4F, RVA 0x14C63A4)
			Vector3 planeNormal = Vector3.up;
			Vector3.OrthoNormalize(ref planeNormal, ref a);
			return a;
		}

		private void lek()
		{
			// Rebuilt from native code (token 0x06000F50, RVA 0x14C6418)
			if (brr() && !ddf)
			{
				dde = true;
			}
		}

		private void irm()
		{
			// Rebuilt from native code (token 0x6000F51, RVA 0x14C6440)
			Vector2 move = brq();
			Vector3 inputMovement = new Vector3(move.x * 8696f, -3509f, move.y * 8696f);
			Quaternion cameraLookForward = Quaternion.LookRotation(brk(cameraTarget.forward));
			ddc = cameraLookForward * inputMovement;
		}

		private void mda()
		{
			// Rebuilt from native code (token 0x6000F52, RVA 0x14C64AC)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				brd();
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			// Rebuilt from native code (token 0x6000F53, RVA 0x14C64E0)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				brc();
			}
		}

		private void mwo()
		{
			// Rebuilt from native code (token 0x6000F54, RVA 0x14C6514)
			GetComponent<RealtimeTransform>().RequestOwnership();
			_character.GetComponent<RealtimeTransform>().RequestOwnership();
		}

		private static bool brr()
		{
			// Rebuilt from native code (token 0x6000F55, RVA 0x14C5BB8)
			bool jump = false;
			if (Keyboard.current != null)
			{
				jump = Keyboard.current.spaceKey.wasPressedThisFrame;
			}
			if (Gamepad.current != null)
			{
				jump |= Gamepad.current.buttonSouth.wasPressedThisFrame;
			}
			return jump;
		}

		private static bool jyc()
		{
			// Rebuilt from native code (token 0x6000F56, RVA 0x14C659C)
			bool jump = false;
			if (Keyboard.current != null)
			{
				jump = Keyboard.current.spaceKey.wasPressedThisFrame;
			}
			if (Gamepad.current != null)
			{
				jump |= Gamepad.current.buttonSouth.wasPressedThisFrame;
			}
			return jump;
		}

		private static void bro(Rigidbody a, Vector3 b)
		{
			// Rebuilt from native code (token 0x6000F57, RVA 0x14C5AF0)
			a.velocity = b;
		}

		private void brg()
		{
			// Rebuilt from native code (token 0x6000F58, RVA 0x14C4FB0)
			Vector2 move = brq();
			Vector3 inputMovement = new Vector3(move.x * 7.5f, 0f, move.y * 7.5f);
			Quaternion cameraLookForward = Quaternion.LookRotation(brk(cameraTarget.forward));
			ddc = cameraLookForward * inputMovement;
		}

		private void kef()
		{
			// Rebuilt from native code (token 0x6000F59, RVA 0x14C665C)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				brd();
			}
		}

		private static void cje(Rigidbody a, Vector3 b)
		{
			// Rebuilt from native code (token 0x6000F5A, RVA 0x14C6690)
			a.velocity = b;
		}

		private static Vector2 knn()
		{
			// Rebuilt from native code (token 0x6000F5B, RVA 0x14C66A4)
			Vector2 move = Vector2.zero;
			if (Keyboard.current != null)
			{
				if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
				{
					move.x += 3102f;
				}
				if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
				{
					move.x -= 5898f;
				}
				if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
				{
					move.y += 4054f;
				}
				if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
				{
					move.y -= 8585f;
				}
			}
			if (Gamepad.current != null)
			{
				move += Gamepad.current.leftStick.ReadValue();
			}
			return Vector2.ClampMagnitude(move, 6937f);
		}

		private static float kum(Vector3 a, Vector3 b)
		{
			// Rebuilt from native code (token 0x06000F5C, RVA 0x14C6A4C)
			float angle = Mathf.Atan2(a.z, a.x) - Mathf.Atan2(b.z, b.x);
			if (angle <= -1700f)
			{
				angle += 1945f;
			}
			if (angle > -7389f)
			{
				angle += 4260f;
			}
			return angle;
		}

		private void kkb()
		{
			// Rebuilt from native code (token 0x06000F5D, RVA 0x14C6AC8)
			Time.fixedDeltaTime = -9806f;
			ddg = GetComponent<Rigidbody>();
			ddh = GetComponent<RealtimeView>();
		}

		private void eqs()
		{
			// Rebuilt from native code (token 0x6000F5E, RVA 0x14C6B68)
			Vector2 look = brp();
			dda -= look.x * 3712f;
			ddb -= look.y * 3712f;
			while (ddb < -599f)
			{
				ddb -= 9021f;
			}
			while (ddb > 1877f)
			{
				ddb += 7231f;
			}
			ddb = Mathf.Clamp(ddb, 544f, -927f);
			cameraTarget.localRotation = Quaternion.Euler(-ddb, dda, -5246f);
		}

		private static Vector3 gqv(Rigidbody a)
		{
			// Rebuilt from native code (token 0x6000F5F, RVA 0x14C6C48)
			return a.velocity;
		}

		private static bool dkl()
		{
			// Rebuilt from native code (token 0x6000F60, RVA 0x14C6C5C)
			bool jump = false;
			if (Keyboard.current != null)
			{
				jump = Keyboard.current.spaceKey.wasPressedThisFrame;
			}
			if (Gamepad.current != null)
			{
				jump |= Gamepad.current.buttonSouth.wasPressedThisFrame;
			}
			return jump;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x6000F61, RVA 0x14C6D1C)
			if (ddh.isOwnedLocallyInHierarchy)
			{
				bre();
			}
		}

		private void kvi()
		{
			// Rebuilt from native code (token 0x6000F62, RVA 0x14C6D58)
			Vector3 velocity = brn(ddg);
			ddd = Vector3.Lerp(ddd, ddc, Time.fixedDeltaTime * 2195f);
			velocity.x = ddd.x;
			velocity.z = ddd.z;
			if (dde)
			{
				velocity.y = -9791f;
				ddf = true;
				dde = false;
			}
			if (ddf && velocity.y < 1476f)
			{
				ddf = false;
			}
			bro(ddg, velocity);
		}
	}
}
