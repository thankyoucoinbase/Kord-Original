using System;
using UnityEditor;
using UnityEngine;

namespace TMPro
{
	[RequireComponent(typeof(MeshRenderer))]
	[ExecuteAlways]
	public class TMP_SubMesh : MonoBehaviour
	{
		[SerializeField]
		private TMP_FontAsset m_fontAsset;

		[SerializeField]
		private TMP_SpriteAsset m_spriteAsset;

		[SerializeField]
		private Material m_material;

		[SerializeField]
		private Material m_sharedMaterial;

		private Material m_fallbackMaterial;

		private Material m_fallbackSourceMaterial;

		[SerializeField]
		private bool m_isDefaultMaterial;

		[SerializeField]
		private float m_padding;

		[SerializeField]
		private Renderer m_renderer;

		private MeshFilter m_meshFilter;

		private Mesh m_mesh;

		[SerializeField]
		private TextMeshPro m_TextComponent;

		[NonSerialized]
		private bool m_isRegisteredForEvents;

		public TMP_FontAsset fontAsset
		{
			get
			{
				return m_fontAsset;
			}
			set
			{
				m_fontAsset = value;
			}
		}

		public TMP_SpriteAsset spriteAsset
		{
			get
			{
				return m_spriteAsset;
			}
			set
			{
				m_spriteAsset = value;
			}
		}

		public Material material
		{
			get
			{
				return GetMaterial(m_sharedMaterial);
			}
			set
			{
				if (m_sharedMaterial.GetInstanceID() != value.GetInstanceID())
				{
					m_sharedMaterial = (m_material = value);
					m_padding = GetPaddingForMaterial();
					SetVerticesDirty();
					SetMaterialDirty();
				}
			}
		}

		public Material sharedMaterial
		{
			get
			{
				return m_sharedMaterial;
			}
			set
			{
				SetSharedMaterial(value);
			}
		}

		public Material fallbackMaterial
		{
			get
			{
				return m_fallbackMaterial;
			}
			set
			{
				if (!(m_fallbackMaterial == value))
				{
					if (m_fallbackMaterial != null && m_fallbackMaterial != value)
					{
						TMP_MaterialManager.ReleaseFallbackMaterial(m_fallbackMaterial);
					}
					m_fallbackMaterial = value;
					TMP_MaterialManager.AddFallbackMaterialReference(m_fallbackMaterial);
					SetSharedMaterial(m_fallbackMaterial);
				}
			}
		}

		public Material fallbackSourceMaterial
		{
			get
			{
				return m_fallbackSourceMaterial;
			}
			set
			{
				m_fallbackSourceMaterial = value;
			}
		}

		public bool isDefaultMaterial
		{
			get
			{
				return m_isDefaultMaterial;
			}
			set
			{
				m_isDefaultMaterial = value;
			}
		}

		public float padding
		{
			get
			{
				return m_padding;
			}
			set
			{
				m_padding = value;
			}
		}

		public new Renderer renderer
		{
			get
			{
				if (m_renderer == null)
				{
					m_renderer = GetComponent<Renderer>();
				}
				return m_renderer;
			}
		}

		public MeshFilter meshFilter
		{
			get
			{
				if (m_meshFilter == null)
				{
					m_meshFilter = GetComponent<MeshFilter>();
					if (m_meshFilter == null)
					{
						m_meshFilter = base.gameObject.AddComponent<MeshFilter>();
						m_meshFilter.hideFlags = HideFlags.HideAndDontSave | HideFlags.HideInInspector;
					}
				}
				return m_meshFilter;
			}
		}

		public Mesh mesh
		{
			get
			{
				if (m_mesh == null)
				{
					m_mesh = new Mesh();
					m_mesh.hideFlags = HideFlags.HideAndDontSave;
				}
				return m_mesh;
			}
			set
			{
				m_mesh = value;
			}
		}

		public TMP_Text textComponent
		{
			get
			{
				if (m_TextComponent == null)
				{
					m_TextComponent = GetComponentInParent<TextMeshPro>();
				}
				return m_TextComponent;
			}
		}

		public static TMP_SubMesh AddSubTextObject(TextMeshPro textComponent, MaterialReference materialReference)
		{
			GameObject obj = new GameObject("TMP SubMesh [" + materialReference.material.name + "]", typeof(TMP_SubMesh))
			{
				hideFlags = HideFlags.DontSave
			};
			TMP_SubMesh component = obj.GetComponent<TMP_SubMesh>();
			obj.transform.SetParent(textComponent.transform, worldPositionStays: false);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
			obj.layer = textComponent.gameObject.layer;
			component.m_TextComponent = textComponent;
			component.m_fontAsset = materialReference.fontAsset;
			component.m_spriteAsset = materialReference.spriteAsset;
			component.m_isDefaultMaterial = materialReference.isDefaultMaterial;
			component.SetSharedMaterial(materialReference.material);
			component.renderer.sortingLayerID = textComponent.renderer.sortingLayerID;
			component.renderer.sortingOrder = textComponent.renderer.sortingOrder;
			return component;
		}

		private void OnEnable()
		{
			if (!m_isRegisteredForEvents)
			{
				TMPro_EventManager.MATERIAL_PROPERTY_EVENT.Add(ON_MATERIAL_PROPERTY_CHANGED);
				TMPro_EventManager.FONT_PROPERTY_EVENT.Add(ON_FONT_PROPERTY_CHANGED);
				TMPro_EventManager.DRAG_AND_DROP_MATERIAL_EVENT.Add(ON_DRAG_AND_DROP_MATERIAL);
				TMPro_EventManager.SPRITE_ASSET_PROPERTY_EVENT.Add(ON_SPRITE_ASSET_PROPERTY_CHANGED);
				m_isRegisteredForEvents = true;
			}
			if (base.hideFlags != HideFlags.DontSave)
			{
				base.hideFlags = HideFlags.DontSave;
			}
			meshFilter.sharedMesh = mesh;
			if (m_sharedMaterial != null)
			{
				m_sharedMaterial.SetVector(ShaderUtilities.ID_ClipRect, new Vector4(-32767f, -32767f, 32767f, 32767f));
			}
		}

		private void OnDisable()
		{
			m_meshFilter.sharedMesh = null;
			if (m_fallbackMaterial != null)
			{
				TMP_MaterialManager.ReleaseFallbackMaterial(m_fallbackMaterial);
				m_fallbackMaterial = null;
			}
		}

		private void OnDestroy()
		{
			if (m_mesh != null)
			{
				UnityEngine.Object.DestroyImmediate(m_mesh);
			}
			if (m_fallbackMaterial != null)
			{
				TMP_MaterialManager.ReleaseFallbackMaterial(m_fallbackMaterial);
				m_fallbackMaterial = null;
			}
			TMPro_EventManager.MATERIAL_PROPERTY_EVENT.Remove(ON_MATERIAL_PROPERTY_CHANGED);
			TMPro_EventManager.FONT_PROPERTY_EVENT.Remove(ON_FONT_PROPERTY_CHANGED);
			TMPro_EventManager.DRAG_AND_DROP_MATERIAL_EVENT.Remove(ON_DRAG_AND_DROP_MATERIAL);
			TMPro_EventManager.SPRITE_ASSET_PROPERTY_EVENT.Remove(ON_SPRITE_ASSET_PROPERTY_CHANGED);
			m_isRegisteredForEvents = false;
			if (m_TextComponent != null)
			{
				m_TextComponent.havePropertiesChanged = true;
				m_TextComponent.SetAllDirty();
			}
		}

		private void ON_MATERIAL_PROPERTY_CHANGED(bool isChanged, Material mat)
		{
			if (m_sharedMaterial == null)
			{
				return;
			}
			int instanceID = mat.GetInstanceID();
			int instanceID2 = m_sharedMaterial.GetInstanceID();
			int num = ((!(m_fallbackSourceMaterial == null)) ? m_fallbackSourceMaterial.GetInstanceID() : 0);
			bool flag = m_sharedMaterial.HasProperty(ShaderUtilities.ShaderTag_CullMode);
			float value = 0f;
			if (flag)
			{
				value = textComponent.fontSharedMaterial.GetFloat(ShaderUtilities.ShaderTag_CullMode);
				m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_CullMode, value);
			}
			if (instanceID != instanceID2)
			{
				if (!(m_fallbackMaterial != null) || num != instanceID || !TMP_Settings.matchMaterialPreset)
				{
					return;
				}
				TMP_MaterialManager.CopyMaterialPresetProperties(mat, m_fallbackMaterial);
				if (flag)
				{
					m_fallbackMaterial.SetFloat(ShaderUtilities.ShaderTag_CullMode, value);
				}
			}
			m_padding = GetPaddingForMaterial();
			m_TextComponent.havePropertiesChanged = true;
			m_TextComponent.SetVerticesDirty();
		}

		private void ON_DRAG_AND_DROP_MATERIAL(GameObject obj, Material currentMaterial, Material newMaterial)
		{
			if ((obj == base.gameObject || PrefabUtility.GetCorrespondingObjectFromSource(base.gameObject) == obj) && m_isDefaultMaterial)
			{
				if (m_renderer == null)
				{
					m_renderer = GetComponent<Renderer>();
				}
				Undo.RecordObject(this, "Material Assignment");
				Undo.RecordObject(m_renderer, "Material Assignment");
				SetSharedMaterial(newMaterial);
				m_TextComponent.havePropertiesChanged = true;
			}
		}

		private void ON_SPRITE_ASSET_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj)
		{
			if (m_TextComponent != null)
			{
				m_TextComponent.havePropertiesChanged = true;
			}
		}

		private void ON_FONT_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object fontAsset)
		{
			if (m_fontAsset != null && fontAsset.GetInstanceID() == m_fontAsset.GetInstanceID() && m_fallbackMaterial != null && TMP_Settings.matchMaterialPreset)
			{
				TMP_MaterialManager.ReleaseFallbackMaterial(m_fallbackMaterial);
				TMP_MaterialManager.CleanupFallbackMaterials();
			}
		}

		private void ON_TMP_SETTINGS_CHANGED()
		{
		}

		public void DestroySelf()
		{
			UnityEngine.Object.Destroy(base.gameObject, 1f);
		}

		private Material GetMaterial(Material mat)
		{
			if (m_renderer == null)
			{
				m_renderer = GetComponent<Renderer>();
			}
			if (m_material == null || m_material.GetInstanceID() != mat.GetInstanceID())
			{
				m_material = CreateMaterialInstance(mat);
			}
			m_sharedMaterial = m_material;
			m_padding = GetPaddingForMaterial();
			SetVerticesDirty();
			SetMaterialDirty();
			return m_sharedMaterial;
		}

		private Material CreateMaterialInstance(Material source)
		{
			Material obj = new Material(source)
			{
				shaderKeywords = source.shaderKeywords
			};
			obj.name += " (Instance)";
			return obj;
		}

		private Material GetSharedMaterial()
		{
			if (m_renderer == null)
			{
				m_renderer = GetComponent<Renderer>();
			}
			return m_renderer.sharedMaterial;
		}

		private void SetSharedMaterial(Material mat)
		{
			m_sharedMaterial = mat;
			m_padding = GetPaddingForMaterial();
			SetMaterialDirty();
			if (m_sharedMaterial != null)
			{
				base.gameObject.name = "TMP SubMesh [" + m_sharedMaterial.name + "]";
			}
		}

		public float GetPaddingForMaterial()
		{
			return ShaderUtilities.GetPadding(m_sharedMaterial, m_TextComponent.extraPadding, m_TextComponent.isUsingBold);
		}

		public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold)
		{
			m_padding = ShaderUtilities.GetPadding(m_sharedMaterial, isExtraPadding, isUsingBold);
		}

		public void SetVerticesDirty()
		{
			if (base.enabled && m_TextComponent != null)
			{
				m_TextComponent.havePropertiesChanged = true;
				m_TextComponent.SetVerticesDirty();
			}
		}

		public void SetMaterialDirty()
		{
			UpdateMaterial();
		}

		protected void UpdateMaterial()
		{
			if (!(renderer == null) && !(m_sharedMaterial == null))
			{
				m_renderer.sharedMaterial = m_sharedMaterial;
				if (m_sharedMaterial.HasProperty(ShaderUtilities.ShaderTag_CullMode))
				{
					float value = textComponent.fontSharedMaterial.GetFloat(ShaderUtilities.ShaderTag_CullMode);
					m_sharedMaterial.SetFloat(ShaderUtilities.ShaderTag_CullMode, value);
				}
				if (m_sharedMaterial != null && base.gameObject.name != "TMP SubMesh [" + m_sharedMaterial.name + "]")
				{
					base.gameObject.name = "TMP SubMesh [" + m_sharedMaterial.name + "]";
				}
			}
		}
	}
}
