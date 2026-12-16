using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class i : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[Serializable]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class PuzzleTarget
	{
		// .ctor rebuilt from native code (token 0x06000062, RVA 0x1420830): only calls the base constructor

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Image image;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Sprite changedSprite;

		[HideInInspector]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public bool activated;
	}

	[Header("Targets")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public PuzzleTarget[] targets;

	[Header("Completion")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject puzzleRoot;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject finalImage;

	[Header("Drag Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool returnToStartOnRelease;

	private RectTransform bsw;

	private RectTransform bsx;

	private Canvas bsy;

	private Vector2 bsz;

	private Vector2 bta;

	private int btb;

	private bool btc;

	private readonly Vector3[] btd;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x0600004C, RVA 0x141EF64)
		bsw = GetComponent<RectTransform>();
		bsx = bsw.parent as RectTransform;
		bsy = GetComponentInParent<Canvas>();
		bsz = bsw.anchoredPosition;
		if (finalImage != null)
		{
			finalImage.SetActive(false);
		}
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnEndDrag(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x0600004D, RVA 0x141F0CC)
		if (!btc && returnToStartOnRelease)
		{
			bsw.anchoredPosition = bsz;
		}
	}

	public void mqs(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x0600004E, RVA 0x141F108)
		if (!btc && returnToStartOnRelease)
		{
			bsw.anchoredPosition = bsz;
		}
	}

	private void fm()
	{
		// Rebuilt from native code (token 0x0600004F, RVA 0x141F144)
		Rect rect = fn(bsw);
		foreach (PuzzleTarget target in targets)
		{
			if (target.activated || target.image == null || target.changedSprite == null)
			{
				continue;
			}
			Rect targetRect = fn(target.image.rectTransform);
			if (targetRect.yMin < rect.yMax && targetRect.yMax > rect.yMin && targetRect.xMin < rect.xMax && targetRect.xMax > rect.xMin)
			{
				target.image.sprite = target.changedSprite;
				target.activated = true;
				btb++;
				if (btb >= targets.Length)
				{
					fo();
					return;
				}
			}
		}
	}

	private void fo()
	{
		// Rebuilt from native code (token 0x06000050, RVA 0x141F4EC)
		if (btc)
		{
			return;
		}
		btc = true;
		if (finalImage != null)
		{
			finalImage.SetActive(true);
		}
		if (puzzleRoot != null)
		{
			puzzleRoot.SetActive(false);
		}
	}

	private void gjr()
	{
		// Rebuilt from native code (token 0x06000051, RVA 0x141F5C0)
		Rect rect = fn(bsw);
		foreach (PuzzleTarget target in targets)
		{
			if (target.activated || target.image == null || target.changedSprite == null)
			{
				continue;
			}
			Rect targetRect = fn(target.image.rectTransform);
			if (targetRect.yMin < rect.yMax && targetRect.yMax > rect.yMin && targetRect.xMin < rect.xMax && targetRect.xMax > rect.xMin)
			{
				target.image.sprite = target.changedSprite;
				target.activated = true;
				btb++;
				if (btb >= targets.Length)
				{
					fo();
					return;
				}
			}
		}
	}

	public void mvb(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x06000052, RVA 0x141F778)
		if (btc || bsx == null)
		{
			return;
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
		{
			Vector2 delta = localPoint - bta;
			bsw.anchoredPosition += delta;
			bta = localPoint;
		}
		fm();
	}

	private Rect fn(RectTransform a)
	{
		// Rebuilt from native code (token 0x06000053, RVA 0x141F2FC)
		a.GetWorldCorners(btd);
		Camera cam = (bsy != null && bsy.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay) ? bsy.rootCanvas.worldCamera : null;
		Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, btd[0]);
		Vector2 max = min;
		for (int k = 1; k < 4; k++)
		{
			Vector2 point = RectTransformUtility.WorldToScreenPoint(cam, btd[k]);
			min = Vector2.Min(min, point);
			max = Vector2.Max(max, point);
		}
		return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
	}

	private void myh()
	{
		// Rebuilt from native code (token 0x06000054, RVA 0x141F8B4)
		Rect rect = fn(bsw);
		foreach (PuzzleTarget target in targets)
		{
			if (target.activated || target.image == null || target.changedSprite == null)
			{
				continue;
			}
			Rect targetRect = fn(target.image.rectTransform);
			if (targetRect.yMin < rect.yMax && targetRect.yMax > rect.yMin && targetRect.xMin < rect.xMax && targetRect.xMax > rect.xMin)
			{
				target.image.sprite = target.changedSprite;
				target.activated = true;
				btb++;
				if (btb >= targets.Length)
				{
					fo();
					return;
				}
			}
		}
	}

	public void dxq(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x06000055, RVA 0x141FA6C)
		if (!btc && bsx != null)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out bta);
			fm();
		}
	}

	public void ibz(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x06000056, RVA 0x141FB70)
		if (btc || bsx == null)
		{
			return;
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
		{
			Vector2 delta = localPoint - bta;
			bsw.anchoredPosition += delta;
			bta = localPoint;
		}
		fm();
	}

	public void eho(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x06000057, RVA 0x141FCAC)
		if (!btc && returnToStartOnRelease)
		{
			bsw.anchoredPosition = bsz;
		}
	}

	public void oti(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x06000058, RVA 0x141FCE8)
		if (!btc && returnToStartOnRelease)
		{
			bsw.anchoredPosition = bsz;
		}
	}

	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	public void OnDrag(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x06000059, RVA 0x141FD24)
		if (btc || bsx == null)
		{
			return;
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
		{
			Vector2 delta = localPoint - bta;
			bsw.anchoredPosition += delta;
			bta = localPoint;
		}
		fm();
	}

	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnBeginDrag(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x0600005A, RVA 0x141FE60)
		if (!btc && bsx != null)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out bta);
			fm();
		}
	}

	private void crw()
	{
		// Rebuilt from native code (token 0x0600005B, RVA 0x141FF64)
		Rect rect = fn(bsw);
		foreach (PuzzleTarget target in targets)
		{
			if (target.activated || target.image == null || target.changedSprite == null)
			{
				continue;
			}
			Rect targetRect = fn(target.image.rectTransform);
			if (targetRect.yMin < rect.yMax && targetRect.yMax > rect.yMin && targetRect.xMin < rect.xMax && targetRect.xMax > rect.xMin)
			{
				target.image.sprite = target.changedSprite;
				target.activated = true;
				btb++;
				if (btb >= targets.Length)
				{
					fo();
					return;
				}
			}
		}
	}

	public void oib(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x0600005C, RVA 0x142011C)
		if (!btc && bsx != null)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out bta);
			fm();
		}
	}

	public void hlc(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x0600005D, RVA 0x1420220)
		if (btc || bsx == null)
		{
			return;
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
		{
			Vector2 delta = localPoint - bta;
			bsw.anchoredPosition += delta;
			bta = localPoint;
		}
		fm();
	}

	private Rect mjm(RectTransform a)
	{
		// Rebuilt from native code (token 0x0600005E, RVA 0x142035C)
		a.GetWorldCorners(btd);
		Camera cam = (bsy != null && bsy.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay) ? bsy.rootCanvas.worldCamera : null;
		Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, btd[0]);
		Vector2 max = min;
		for (int k = 1; k < 4; k++)
		{
			Vector2 point = RectTransformUtility.WorldToScreenPoint(cam, btd[k]);
			min = Vector2.Min(min, point);
			max = Vector2.Max(max, point);
		}
		return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
	}

	public void hxx(PointerEventData eventData)
	{
		// Rebuilt from native code (token 0x0600005F, RVA 0x142054C)
		if (btc || bsx == null)
		{
			return;
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(bsx, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
		{
			Vector2 delta = localPoint - bta;
			bsw.anchoredPosition += delta;
			bta = localPoint;
		}
		fm();
	}

	private void keh()
	{
		// Rebuilt from native code (token 0x06000060, RVA 0x1420688)
		if (btc)
		{
			return;
		}
		btc = true;
		if (finalImage != null)
		{
			finalImage.SetActive(true);
		}
		if (puzzleRoot != null)
		{
			puzzleRoot.SetActive(false);
		}
	}

	private void go()
	{
		// Rebuilt from native code (token 0x06000061, RVA 0x142075C)
		if (btc)
		{
			return;
		}
		btc = true;
		if (finalImage != null)
		{
			finalImage.SetActive(true);
		}
		if (puzzleRoot != null)
		{
			puzzleRoot.SetActive(false);
		}
	}

	public i()
	{
		// Rebuilt from native code (token 0x0600004B, RVA 0x141EEF8)
		returnToStartOnRelease = true;
		btd = new Vector3[4];
	}
}
