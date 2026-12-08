using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SDG.Unturned;
using UnityEngine;
using UnityEngine.Rendering;

public static class FxTextureLibrary
{
	private static readonly Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

	private static Texture2D flareSoft;

	private static Texture2D surfaceGrain;

	private static Texture2D F0452;

	private static Texture2D F0453;

	private static Texture2D F0454;

	private static Texture2D F0455;

	private static Texture2D F0456;

	private static Texture2D F0457;

	private static Texture2D F0458;

	private static Shader F0459;

	private static Shader F0460;

	private static Shader F0461;

	private static Shader F0462;

	private static bool F0463;

	private static string F0464;

	private static bool F0465;

	public static Texture2D FlareSoft => FlareSoft();

	public static Texture2D SurfaceGrain => SurfaceGrain();

	public static Texture2D CrispSakuraPetal => M0557();

	public static Texture2D CrispRainNeedle => M0558();

	public static Texture2D CrispRainRipple => M0559();

	public static Texture2D CrispSnowFlake => M0560();

	public static Texture2D CrispBoltBeam => M0561();

	public static Texture2D CrispBlossomCluster => M0562();

	public static Texture2D CrispRuneMote => M0563();

	public static Texture2D StarGlint => GetTexture("star_glint");

	public static Texture2D SparkStreak => GetTexture("spark_streak");

	public static Texture2D RingShockwave => GetTexture("ring_shockwave");

	public static Texture2D SmokeWisp => GetTexture("smoke_wisp");

	public static Texture2D LightningArc => GetTexture("lightning_arc");

	public static Texture2D SakuraPetal => GetTexture("sakura_petal");

	public static Texture2D SnowCrystal => GetTexture("snow_crystal");

	public static Texture2D ScorchCrater => GetTexture("scorch_crater");

	public static Texture2D MagicRune => GetTexture("magic_rune");

	public static Texture2D MuzzleFlash => GetTexture("muzzle_flash");

	public static Texture2D FlameJet => GetTexture("flame_jet");

	private static string M0532()
	{
		return null;
	}

	public static Texture2D GetTexture(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return FlareSoft();
		}
		if (textureCache.TryGetValue(P_0, out var value) && (Object)(object)value != (Object)null)
		{
			return value;
		}
		Texture2D val = LoadEmbeddedTexture(P_0);
		if ((Object)(object)val == (Object)null)
		{
			val = FlareSoft();
		}
		textureCache[P_0] = val;
		return val;
	}

	private static Texture2D LoadEmbeddedTexture(string P_0)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		string text = (P_0.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? P_0 : (P_0 + ".png"));
		if (!EmbeddedAssetStore.TryReadResource("VfxAssets/" + text, out var array) || array == null || array.Length < 16)
		{
			return null;
		}
		try
		{
			Texture2D val = new Texture2D(2, 2, (TextureFormat)4, true)
			{
				name = "__thojyy_vfx_" + P_0,
				wrapMode = (TextureWrapMode)1,
				filterMode = (FilterMode)1,
				hideFlags = (HideFlags)61
			};
			if (ImageConversion.LoadImage(val, array, false))
			{
				((Texture)val).wrapMode = (TextureWrapMode)1;
				((Texture)val).filterMode = (FilterMode)1;
				val.Apply(true, true);
				return val;
			}
			Object.Destroy((Object)(object)val);
		}
		catch
		{
		}
		finally
		{
			NativeSecurity.ZeroMemory(array);
		}
		return null;
	}

	private static Texture2D FlareSoft()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)flareSoft != (Object)null)
		{
			return flareSoft;
		}
		flareSoft = new Texture2D(128, 128, (TextureFormat)4, false)
		{
			name = "__thojyy_vfx_fallback",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[16384];
		float num = 2f / 127f;
		for (int i = 0; i < 128; i++)
		{
			float num2 = (float)i * num - 1f;
			for (int j = 0; j < 128; j++)
			{
				float num3 = (float)j * num - 1f;
				float num4 = Mathf.Sqrt(num3 * num3 + num2 * num2);
				float num5 = Mathf.Clamp01(1f - num4);
				num5 = num5 * num5 * (3f - 2f * num5);
				byte b = (byte)Mathf.RoundToInt(num5 * Mathf.Exp((0f - num4) * num4 * 3.4f) * 255f);
				array[i * 128 + j] = new Color32(b, b, b, b);
			}
		}
		flareSoft.SetPixels32(array);
		flareSoft.Apply(false, true);
		return flareSoft;
	}

	private static void EnsureShaders()
	{
		if (!F0463)
		{
			F0463 = true;
			F0459 = FindFirstShader("Legacy Shaders/Particles/Additive", "Particles/Additive", "Sprites/Default", "Hidden/Internal-Colored");
			F0460 = FindFirstShader("Legacy Shaders/Particles/Alpha Blended", "Particles/Alpha Blended", "Sprites/Default", "Hidden/Internal-Colored");
			F0461 = FindFirstShader("Hidden/Internal-Colored", "Unlit/Color", "Standard", "Sprites/Default");
			F0462 = FindFirstShader("Standard", "Legacy Shaders/Diffuse", "Unlit/Color");
		}
	}

	private static Shader FindFirstShader(params string[] P_0)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			Shader val = Shader.Find(P_0[i]);
			if ((Object)(object)val != (Object)null && val.isSupported)
			{
				return val;
			}
		}
		Shader[] array = Resources.FindObjectsOfTypeAll<Shader>();
		for (int j = 0; j < P_0.Length; j++)
		{
			for (int k = 0; k < array.Length; k++)
			{
				if ((Object)(object)array[k] != (Object)null && array[k].isSupported && string.Equals(((Object)array[k]).name, P_0[j], StringComparison.OrdinalIgnoreCase))
				{
					return array[k];
				}
			}
		}
		for (int l = 0; l < P_0.Length; l++)
		{
			Shader val2 = Shader.Find(P_0[l]);
			if ((Object)(object)val2 != (Object)null)
			{
				return val2;
			}
		}
		return null;
	}

	public static Shader AdditiveShader()
	{
		EnsureShaders();
		return F0459;
	}

	public static Shader AlphaShader()
	{
		EnsureShaders();
		return F0460;
	}

	public static Material CreateAdditiveMaterial(Texture2D P_0, Color P_1, int P_2 = 3150)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_003a: Expected Obj, but got Unknown
		Shader val = AdditiveShader();
		Material val2 = new Material(((Object)(object)val != (Object)null) ? val : Shader.Find("Sprites/Default"))
		{
			hideFlags = (HideFlags)61,
			renderQueue = P_2
		};
		ApplyMaterialTexture(val2, P_0, P_1, true);
		return val2;
	}

	public static Material CreateAlphaMaterial(Texture2D P_0, Color P_1, int P_2 = 3080)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_003a: Expected Obj, but got Unknown
		Shader val = AlphaShader();
		Material val2 = new Material(((Object)(object)val != (Object)null) ? val : Shader.Find("Sprites/Default"))
		{
			hideFlags = (HideFlags)61,
			renderQueue = P_2
		};
		ApplyMaterialTexture(val2, P_0, P_1, false);
		return val2;
	}

	public static Texture2D SurfaceGrain()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)surfaceGrain != (Object)null)
		{
			return surfaceGrain;
		}
		surfaceGrain = new Texture2D(64, 64, (TextureFormat)4, false, false)
		{
			hideFlags = (HideFlags)61,
			wrapMode = (TextureWrapMode)0,
			filterMode = (FilterMode)1
		};
		Color32[] array = new Color32[4096];
		for (int i = 0; i < 64; i++)
		{
			float num = (float)i / 64f;
			for (int j = 0; j < 64; j++)
			{
				float num2 = (float)j / 64f;
				float num3 = Mathf.Sin((num2 * 6f + num * 2f) * (float)Math.PI * 2f) * 0.032f + Mathf.Cos((num * 10f - num2 * 3f) * (float)Math.PI * 2f) * 0.028f;
				uint num4 = (uint)((j * 73856093) ^ (i * 19349663) ^ -1640531527L);
				float num5 = ((float)(uint)(((int)(num4 ^ (num4 >> 13)) * -2048144789) & 0xFF) / 255f - 0.5f) * 0.055f;
				byte b = (byte)Mathf.RoundToInt(Mathf.Clamp01(0.92f + num3 + num5) * 255f);
				array[i * 64 + j] = new Color32(b, b, b, byte.MaxValue);
			}
		}
		surfaceGrain.SetPixels32(array);
		surfaceGrain.Apply(false, false);
		return surfaceGrain;
	}

	public static Material CreateStandardMaterial(Color P_0, float P_1 = 0.22f, float P_2 = 0.58f, float P_3 = 0.2f, int P_4 = 2000)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		EnsureShaders();
		Material val = new Material(((Object)(object)F0462 != (Object)null) ? F0462 : (((Object)(object)F0461 != (Object)null) ? F0461 : Shader.Find("Sprites/Default")))
		{
			hideFlags = (HideFlags)61
		};
		if (P_0.a >= 0.99f)
		{
			StandardShaderUtils.setModeToOpaque(val);
			val.renderQueue = P_4;
		}
		else
		{
			StandardShaderUtils.setModeToTransparent(val);
			val.renderQueue = ((P_4 < 2500) ? 3095 : P_4);
		}
		Texture2D val2 = (Texture2D)(object)(val.mainTexture = (Texture)(object)SurfaceGrain());
		if (val.HasProperty("_MainTex"))
		{
			val.SetTexture("_MainTex", (Texture)(object)val2);
		}
		if (val.HasProperty("_EmissionMap"))
		{
			val.SetTexture("_EmissionMap", (Texture)(object)val2);
		}
		if (val.HasProperty("_Metallic"))
		{
			val.SetFloat("_Metallic", P_1);
		}
		if (val.HasProperty("_Glossiness"))
		{
			val.SetFloat("_Glossiness", P_2);
		}
		M0544(val, P_0, P_3);
		return val;
	}

	public static void M0544(Material P_0, Color P_1, float P_2 = 0.2f)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		P_0.color = P_1;
		if (P_0.HasProperty("_Color"))
		{
			P_0.SetColor("_Color", P_1);
		}
		if (P_0.HasProperty("_TintColor"))
		{
			P_0.SetColor("_TintColor", P_1);
		}
		if (P_0.HasProperty("_EmissionColor"))
		{
			if (P_2 > 0.001f && P_0.HasProperty("_EmissionMap") && (Object)(object)P_0.GetTexture("_EmissionMap") == (Object)null)
			{
				P_0.SetTexture("_EmissionMap", (Texture)(object)SurfaceGrain());
			}
			Color val = new Color(P_1.r * P_2, P_1.g * P_2, P_1.b * P_2, 1f);
			P_0.SetColor("_EmissionColor", val);
			StandardShaderUtils.fixupEmission(P_0);
			if (val.maxColorComponent >= 0.01f)
			{
				P_0.EnableKeyword("_EMISSION");
			}
		}
	}

	public static Material CreateUnlitMaterial(Color P_0, int P_1 = 3100)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		EnsureShaders();
		Material val = new Material(((Object)(object)F0461 != (Object)null) ? F0461 : Shader.Find("Sprites/Default"))
		{
			hideFlags = (HideFlags)61,
			renderQueue = P_1
		};
		val.color = P_0;
		if (val.HasProperty("_Color"))
		{
			val.SetColor("_Color", P_0);
		}
		if (val.HasProperty("_TintColor"))
		{
			val.SetColor("_TintColor", P_0);
		}
		if (val.HasProperty("_SrcBlend"))
		{
			val.SetInt("_SrcBlend", 5);
		}
		if (val.HasProperty("_DstBlend"))
		{
			val.SetInt("_DstBlend", (P_0.a < 0.99f) ? 10 : 0);
		}
		if (val.HasProperty("_ZWrite"))
		{
			val.SetInt("_ZWrite", (!(P_0.a < 0.99f)) ? 1 : 0);
		}
		if (val.HasProperty("_Cull"))
		{
			val.SetInt("_Cull", 0);
		}
		if (val.HasProperty("_EmissionColor"))
		{
			val.EnableKeyword("_EMISSION");
			val.SetColor("_EmissionColor", P_0 * 1.4f);
		}
		return val;
	}

	private static void ApplyMaterialTexture(Material P_0, Texture2D P_1, Color P_2, bool P_3)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0 == (Object)null))
		{
			Texture2D val = (((Object)(object)P_1 != (Object)null) ? P_1 : FlareSoft());
			if (P_0.HasProperty("_MainTex"))
			{
				P_0.SetTexture("_MainTex", (Texture)(object)val);
			}
			P_0.mainTexture = (Texture)(object)val;
			P_0.color = P_2;
			if (P_0.HasProperty("_Color"))
			{
				P_0.SetColor("_Color", P_2);
			}
			string text = (((Object)(object)P_0.shader != (Object)null) ? ((Object)P_0.shader).name : string.Empty);
			bool flag = text.IndexOf("Legacy Shaders", StringComparison.OrdinalIgnoreCase) >= 0 || text.Equals("Particles/Additive", StringComparison.OrdinalIgnoreCase) || text.Equals("Particles/Alpha Blended", StringComparison.OrdinalIgnoreCase);
			if (P_0.HasProperty("_TintColor"))
			{
				P_0.SetColor("_TintColor", (Color)(flag ? new Color(P_2.r * 0.55f, P_2.g * 0.55f, P_2.b * 0.55f, P_2.a) : P_2));
			}
			if (P_0.HasProperty("_Mode"))
			{
				P_0.SetFloat("_Mode", P_3 ? 3f : 2f);
			}
			if (P_0.HasProperty("_SrcBlend"))
			{
				P_0.SetInt("_SrcBlend", 5);
			}
			if (P_0.HasProperty("_DstBlend"))
			{
				P_0.SetInt("_DstBlend", P_3 ? 1 : 10);
			}
			if (P_0.HasProperty("_ZWrite"))
			{
				P_0.SetInt("_ZWrite", 0);
			}
			if (P_0.HasProperty("_Cull"))
			{
				P_0.SetInt("_Cull", 0);
			}
			if (P_0.HasProperty("_SoftParticlesEnabled"))
			{
				P_0.SetFloat("_SoftParticlesEnabled", 0f);
			}
			if (P_0.HasProperty("_ColorMode"))
			{
				P_0.SetFloat("_ColorMode", 0f);
			}
		}
	}

	public static void SetMaterialColor(Material P_0, Color P_1)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)P_0 == (Object)null))
		{
			P_0.color = P_1;
			if (P_0.HasProperty("_Color"))
			{
				P_0.SetColor("_Color", P_1);
			}
			if (P_0.HasProperty("_TintColor"))
			{
				string text = (((Object)(object)P_0.shader != (Object)null) ? ((Object)P_0.shader).name : string.Empty);
				bool flag = text.IndexOf("Legacy Shaders", StringComparison.OrdinalIgnoreCase) >= 0 || text.Equals("Particles/Additive", StringComparison.OrdinalIgnoreCase) || text.Equals("Particles/Alpha Blended", StringComparison.OrdinalIgnoreCase);
				P_0.SetColor("_TintColor", (Color)(flag ? new Color(P_1.r * 0.55f, P_1.g * 0.55f, P_1.b * 0.55f, P_1.a) : P_1));
			}
		}
	}

	public static int GetEffectLayer()
	{
		Camera instance = MainCamera.instance;
		if ((Object)(object)instance == (Object)null)
		{
			return 0;
		}
		int cullingMask = instance.cullingMask;
		if ((cullingMask & 1) != 0)
		{
			return 0;
		}
		int[] array = new int[6] { 18, 15, 14, 16, 10, 1 };
		for (int i = 0; i < array.Length; i++)
		{
			if ((cullingMask & (1 << array[i])) != 0)
			{
				return array[i];
			}
		}
		for (int j = 0; j < 32; j++)
		{
			if ((cullingMask & (1 << j)) != 0)
			{
				return j;
			}
		}
		return 0;
	}

	public static void StripColliders(GameObject P_0)
	{
		if ((Object)(object)P_0 == (Object)null)
		{
			return;
		}
		Collider[] componentsInChildren = P_0.GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if ((Object)(object)componentsInChildren[i] != (Object)null)
			{
				Object.Destroy((Object)(object)componentsInChildren[i]);
			}
		}
	}

	public static GameObject CreatePrimitive(PrimitiveType P_0, string P_1, Transform P_2, Vector3 P_3, Vector3 P_4, Material P_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.CreatePrimitive(P_0);
		((Object)val).name = P_1;
		((Object)val).hideFlags = (HideFlags)61;
		val.layer = GetEffectLayer();
		if ((Object)(object)P_2 != (Object)null)
		{
			val.transform.SetParent(P_2, false);
		}
		val.transform.localPosition = P_3;
		val.transform.localScale = P_4;
		StripColliders(val);
		Renderer val2 = default;
		if (val.TryGetComponent<Renderer>(ref val2))
		{
			val2.sharedMaterial = P_5;
			val2.shadowCastingMode = (ShadowCastingMode)0;
			val2.receiveShadows = false;
			val2.lightProbeUsage = (LightProbeUsage)0;
			val2.reflectionProbeUsage = (ReflectionProbeUsage)0;
		}
		return val;
	}

	public static ParticleSystem AddParticleSystem(GameObject P_0, Material P_1, [Optional] ParticleSystemSimulationSpace P_2, int P_3 = 240)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ParticleSystem val = P_0.AddComponent<ParticleSystem>();
		val.Stop(true, (ParticleSystemStopBehavior)0);
		MainModule main = val.main;
		main.playOnAwake = false;
		main.simulationSpace = P_2;
		main.maxParticles = P_3;
		ParticleSystemRenderer val2 = default;
		if (P_0.TryGetComponent<ParticleSystemRenderer>(ref val2))
		{
			val2.renderMode = (ParticleSystemRenderMode)0;
			((Renderer)val2).sharedMaterial = P_1;
			((Renderer)val2).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)val2).receiveShadows = false;
			((Renderer)val2).lightProbeUsage = (LightProbeUsage)0;
			((Renderer)val2).reflectionProbeUsage = (ReflectionProbeUsage)0;
		}
		return val;
	}

	public static float EaseOutCubic(float P_0)
	{
		P_0 = Mathf.Clamp01(P_0);
		float num = 1f - P_0;
		return 1f - num * num * num;
	}

	public static float EaseOutQuint(float P_0)
	{
		P_0 = Mathf.Clamp01(P_0);
		float num = 1f - P_0;
		return 1f - num * num * num * num * num;
	}

	public static float EaseOutBack(float P_0, float P_1 = 1.70158f)
	{
		P_0 = Mathf.Clamp01(P_0) - 1f;
		return P_0 * P_0 * ((P_1 + 1f) * P_0 + P_1) + 1f;
	}

	public static float EaseInOutSine(float P_0)
	{
		P_0 = Mathf.Clamp01(P_0);
		return -0.5f * (Mathf.Cos((float)Math.PI * P_0) - 1f);
	}

	public static float SmoothStepRange(float P_0, float P_1, float P_2)
	{
		if (Mathf.Abs(P_1 - P_0) < 0.0001f)
		{
			if (!(P_2 >= P_1))
			{
				return 0f;
			}
			return 1f;
		}
		float num = Mathf.Clamp01((P_2 - P_0) / (P_1 - P_0));
		return num * num * (3f - 2f * num);
	}

	private static Texture2D M0557()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0452 != (Object)null)
		{
			return F0452;
		}
		Texture2D val = new Texture2D(192, 192, (TextureFormat)4, true)
		{
			name = "__thojyy_crisp_sakura",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[36864];
		for (int i = 0; i < 192; i++)
		{
			float num = (float)i / 191f * 2f - 1f;
			for (int j = 0; j < 192; j++)
			{
				float num2 = (float)j / 191f * 2f - 1f - 0.08f * (num * num - 0.3f) - 0.04f * num;
				float num3 = (num + 0.04f) * 1.16f;
				float num4 = Mathf.Clamp01((num3 + 0.92f) / 1.84f);
				float num5 = 0.64f * Mathf.Pow(Mathf.Sin((float)Math.PI * Mathf.Pow(num4, 0.72f)), 0.85f) + 0.03f;
				float num6 = 0.24f * Mathf.Exp((0f - num2) * num2 * 42f);
				float num7 = 0.88f - num6 - 0.14f * Mathf.Clamp01(Mathf.Abs(num2) - 0.14f);
				float num8 = (Mathf.Abs(num2) - num5) / 0.045f;
				float num9 = (num3 - num7) / 0.045f;
				float num10 = (-0.9f - num3) / 0.045f;
				float num11 = Mathf.Max(num8, Mathf.Max(num9, num10));
				float num12 = 1f - SmoothStepRange(-0.8f, 1f, num11);
				float num13 = Mathf.Sqrt(num2 * num2 + (num3 + 0.35f) * (num3 + 0.35f));
				float num14 = Mathf.Exp((0f - num13) * num13 * 3.8f);
				float num15 = Mathf.Exp((0f - num2) * num2 * 140f) * (1f - num4 * 0.5f) * 0.12f;
				float num16 = Mathf.Clamp01(1f - 0.02f * num14 + num15);
				float num17 = Mathf.Clamp01(Mathf.Lerp(0.84f, 0.95f, num4) - 0.3f * num14 + num15);
				float num18 = Mathf.Clamp01(Mathf.Lerp(0.91f, 0.98f, num4) - 0.14f * num14 + num15 * 0.8f);
				array[i * 192 + j] = Color32.op_Implicit(new Color(num16, num17, num18, num12 * 0.96f));
			}
		}
		val.SetPixels32(array);
		val.Apply(true, true);
		F0452 = val;
		return F0452;
	}

	private static Texture2D M0558()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0453 != (Object)null)
		{
			return F0453;
		}
		Texture2D val = new Texture2D(64, 256, (TextureFormat)4, true)
		{
			name = "__thojyy_crisp_rain",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[16384];
		for (int i = 0; i < 256; i++)
		{
			float num = (float)i / 255f;
			float num2 = ((num < 0.14f) ? SmoothStepRange(0.01f, 0.14f, num) : Mathf.Pow(1f - SmoothStepRange(0.14f, 0.99f, num), 1.35f));
			float num3 = Mathf.Lerp(0.055f, 0.16f, Mathf.Pow(1f - num, 1.5f));
			for (int j = 0; j < 64; j++)
			{
				float num4 = (float)j / 63f * 2f - 1f;
				float num5 = Mathf.Exp((0f - num4 * num4) / (num3 * num3 * 2f));
				float num6 = Mathf.Clamp01(num2 * num5);
				array[i * 64 + j] = Color32.op_Implicit(new Color(1f, 1f, 1f, num6));
			}
		}
		val.SetPixels32(array);
		val.Apply(true, true);
		F0453 = val;
		return F0453;
	}

	private static Texture2D M0559()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0454 != (Object)null)
		{
			return F0454;
		}
		Texture2D val = new Texture2D(128, 128, (TextureFormat)4, true)
		{
			name = "__thojyy_crisp_ripple",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[16384];
		float num = 2f / 127f;
		for (int i = 0; i < 128; i++)
		{
			float num2 = (float)i * num - 1f;
			for (int j = 0; j < 128; j++)
			{
				float num3 = (float)j * num - 1f;
				float num4 = Mathf.Sqrt(num3 * num3 + num2 * num2);
				float num5 = Mathf.Exp(0f - Mathf.Pow((num4 - 0.78f) / 0.055f, 2f));
				float num6 = 0.55f * Mathf.Exp(0f - Mathf.Pow((num4 - 0.46f) / 0.045f, 2f));
				float num7 = 0.25f * Mathf.Exp((0f - num4 * num4) / 0.012f);
				float num8 = 1f - SmoothStepRange(0.92f, 1f, num4);
				float num9 = Mathf.Clamp01((num5 + num6 + num7) * num8);
				array[i * 128 + j] = Color32.op_Implicit(new Color(1f, 1f, 1f, num9));
			}
		}
		val.SetPixels32(array);
		val.Apply(true, true);
		F0454 = val;
		return F0454;
	}

	private static Texture2D M0560()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0455 != (Object)null)
		{
			return F0455;
		}
		Texture2D val = new Texture2D(128, 128, (TextureFormat)4, true)
		{
			name = "__thojyy_crisp_snow",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[16384];
		float num = 2f / 127f;
		for (int i = 0; i < 128; i++)
		{
			float num2 = (float)i * num - 1f;
			for (int j = 0; j < 128; j++)
			{
				float num3 = (float)j * num - 1f;
				float num4 = Mathf.Sqrt(num3 * num3 + num2 * num2);
				float num5 = Mathf.Abs(Mathf.Repeat(Mathf.Atan2(num2, num3) * 3f / (float)Math.PI + 0.5f, 1f) - 0.5f) * ((float)Math.PI / 3f);
				float num6 = num4 * Mathf.Cos(num5);
				float num7 = num4 * Mathf.Sin(num5);
				float num8 = (1f - SmoothStepRange(0.025f, 0.065f, num7)) * (1f - SmoothStepRange(0.68f, 0.86f, num6));
				float num9 = Mathf.Abs((num6 - 0.34f) * 0.72f - num7);
				float num10 = Mathf.Abs((num6 - 0.54f) * 0.72f - num7);
				float num11 = (1f - SmoothStepRange(0.02f, 0.055f, num9)) * SmoothStepRange(0.26f, 0.33f, num6) * (1f - SmoothStepRange(0.56f, 0.68f, num6));
				float num12 = (1f - SmoothStepRange(0.018f, 0.05f, num10)) * SmoothStepRange(0.46f, 0.52f, num6) * (1f - SmoothStepRange(0.7f, 0.8f, num6));
				float num13 = Mathf.Exp((0f - num4 * num4) / 0.032f);
				float num14 = 1f - SmoothStepRange(0.84f, 0.98f, num4);
				float num15 = Mathf.Clamp01(Mathf.Max(Mathf.Max(num8, Mathf.Max(num11, num12)), num13) * num14);
				array[i * 128 + j] = Color32.op_Implicit(new Color(0.95f, 0.98f, 1f, num15));
			}
		}
		val.SetPixels32(array);
		val.Apply(true, true);
		F0455 = val;
		return F0455;
	}

	private static Texture2D M0561()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0456 != (Object)null)
		{
			return F0456;
		}
		Texture2D val = new Texture2D(256, 64, (TextureFormat)4, true)
		{
			name = "__thojyy_crisp_bolt_beam",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[16384];
		for (int i = 0; i < 64; i++)
		{
			float num = (float)i / 63f * 2f - 1f;
			float num2 = Mathf.Exp((0f - num) * num * 18f);
			float num3 = 0.42f * Mathf.Exp((0f - num) * num * 3.6f);
			float num4 = Mathf.Clamp01(num2 + num3) * (1f - SmoothStepRange(0.75f, 1f, Mathf.Abs(num)));
			for (int j = 0; j < 256; j++)
			{
				float num5 = (float)j / 255f;
				float num6 = SmoothStepRange(0f, 0.14f, num5) * (1f - SmoothStepRange(0.84f, 1f, num5));
				float num7 = 0.88f + 0.12f * Mathf.Sin(num5 * (float)Math.PI * 6f);
				float num8 = Mathf.Clamp01(num4 * num6 * num7);
				array[i * 256 + j] = Color32.op_Implicit(new Color(1f, 1f, 1f, num8));
			}
		}
		val.SetPixels32(array);
		val.Apply(true, true);
		F0456 = val;
		return F0456;
	}

	private static Texture2D M0562()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0457 != (Object)null)
		{
			return F0457;
		}
		Texture2D val = new Texture2D(192, 192, (TextureFormat)4, true)
		{
			name = "__thojyy_crisp_blossom",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[36864];
		float num = 0.010471204f;
		for (int i = 0; i < 192; i++)
		{
			float num2 = (float)i * num - 1f;
			for (int j = 0; j < 192; j++)
			{
				float num3 = (float)j * num - 1f;
				float num4 = Mathf.Sqrt(num3 * num3 + num2 * num2);
				float num5 = Mathf.Atan2(num2, num3);
				float num6 = (Mathf.Repeat(num5 / ((float)Math.PI * 2f / 5f) + 0.5f, 1f) - 0.5f) * ((float)Math.PI * 2f / 5f);
				float num7 = num4 * Mathf.Cos(num6);
				float num8 = Mathf.Abs(num4 * Mathf.Sin(num6));
				float num9 = Mathf.Clamp01((num7 - 0.08f) / 0.72f);
				float num10 = 0.28f * Mathf.Sin((float)Math.PI * Mathf.Pow(num9, 0.75f)) + 0.025f;
				float num11 = 0.1f * Mathf.Exp((0f - num8) * num8 * 90f);
				float num12 = Mathf.Max((num8 - num10) / 0.045f, (num7 - (0.82f - num11)) / 0.045f);
				float num13 = (1f - SmoothStepRange(-0.8f, 1f, num12)) * SmoothStepRange(0.05f, 0.14f, num7);
				float num14 = Mathf.Exp((0f - num4 * num4) / 0.026f);
				float num15 = SmoothStepRange(0.11f, 0.16f, num4) * (1f - SmoothStepRange(0.16f, 0.22f, num4)) * Mathf.Clamp01(0.55f + 0.45f * Mathf.Cos(num5 * 10f));
				float num16 = Mathf.Clamp01(Mathf.Max(num13, num14));
				float num17 = Mathf.Clamp01(num4 / 0.8f);
				float num18 = Mathf.Lerp(1f, 1f, num17);
				float num19 = Mathf.Lerp(0.58f, 0.9f, num17);
				float num20 = Mathf.Lerp(0.76f, 0.96f, num17);
				num18 = Mathf.Lerp(num18, 1f, num15 * 0.65f);
				num19 = Mathf.Lerp(num19, 0.84f, num15 * 0.4f);
				num20 = Mathf.Lerp(num20, 0.55f, num15 * 0.55f);
				array[i * 192 + j] = Color32.op_Implicit(new Color(num18, num19, num20, num16 * 0.94f));
			}
		}
		val.SetPixels32(array);
		val.Apply(true, true);
		F0457 = val;
		return F0457;
	}

	private static Texture2D M0563()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)F0458 != (Object)null)
		{
			return F0458;
		}
		Texture2D val = new Texture2D(128, 128, (TextureFormat)4, true)
		{
			name = "__thojyy_crisp_mote",
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		Color32[] array = new Color32[16384];
		float num = 2f / 127f;
		for (int i = 0; i < 128; i++)
		{
			float num2 = (float)i * num - 1f;
			for (int j = 0; j < 128; j++)
			{
				float num3 = (float)j * num - 1f;
				float num4 = Mathf.Abs(num3);
				float num5 = Mathf.Abs(num2);
				float num6 = (num4 + num5) * 0.7071f;
				float num7 = Mathf.Exp(0f - Mathf.Pow((num6 - 0.5f) / 0.065f, 2f));
				float num8 = Mathf.Exp((0f - Mathf.Min(num4, num5)) * 18f) * Mathf.Exp((0f - Mathf.Max(num4, num5)) * 2.2f);
				float num9 = Mathf.Exp((0f - num6) * num6 * 18f);
				float num10 = 1f - SmoothStepRange(0.78f, 0.96f, Mathf.Sqrt(num3 * num3 + num2 * num2));
				float num11 = Mathf.Clamp01((num7 * 0.85f + num8 * 0.9f + num9) * num10);
				array[i * 128 + j] = Color32.op_Implicit(new Color(1f, 1f, 1f, num11));
			}
		}
		val.SetPixels32(array);
		val.Apply(true, true);
		F0458 = val;
		return F0458;
	}

	public static void Cleanup()
	{
		HashSet<Texture2D> hashSet = new HashSet<Texture2D>();
		DestroyTexture(ref flareSoft, hashSet);
		DestroyTexture(ref surfaceGrain, hashSet);
		DestroyTexture(ref F0452, hashSet);
		DestroyTexture(ref F0453, hashSet);
		DestroyTexture(ref F0454, hashSet);
		DestroyTexture(ref F0455, hashSet);
		DestroyTexture(ref F0456, hashSet);
		DestroyTexture(ref F0457, hashSet);
		DestroyTexture(ref F0458, hashSet);
		foreach (Texture2D value in textureCache.Values)
		{
			if ((Object)(object)value != (Object)null && hashSet.Add(value))
			{
				Object.Destroy((Object)(object)value);
			}
		}
		textureCache.Clear();
		F0459 = null;
		F0460 = null;
		F0461 = null;
		F0462 = null;
		F0463 = false;
	}

	private static void DestroyTexture(ref Texture2D P_0, HashSet<Texture2D> P_1)
	{
		if ((Object)(object)P_0 != (Object)null && P_1.Add(P_0))
		{
			Object.Destroy((Object)(object)P_0);
		}
		P_0 = null;
	}
}
