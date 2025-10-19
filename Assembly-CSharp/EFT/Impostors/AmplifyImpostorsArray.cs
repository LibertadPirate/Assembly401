using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using AmplifyImpostors;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace EFT.Impostors
{
	// Token: 0x02001543 RID: 5443
	[CreateAssetMenu(fileName = "ImpostorsArray", order = 86)]
	public class AmplifyImpostorsArray : SerializedScriptableObject
	{
		// Token: 0x140002A6 RID: 678
		// (add) Token: 0x0600ACD2 RID: 44242 RVA: 0x00505260 File Offset: 0x00503460
		// (remove) Token: 0x0600ACD3 RID: 44243 RVA: 0x00505298 File Offset: 0x00503498
		public event Action UnregisterEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140002A7 RID: 679
		// (add) Token: 0x0600ACD4 RID: 44244 RVA: 0x005052D0 File Offset: 0x005034D0
		// (remove) Token: 0x0600ACD5 RID: 44245 RVA: 0x00505308 File Offset: 0x00503508
		public event Action RegisterEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001A3B RID: 6715
		// (get) Token: 0x0600ACD6 RID: 44246 RVA: 0x001EADCE File Offset: 0x001E8FCE
		public int Length
		{
			get
			{
				ResourceKey[] albedoKeys = this.AlbedoKeys;
				if (albedoKeys == null)
				{
					return 0;
				}
				return albedoKeys.Length;
			}
		}

		// Token: 0x17001A3C RID: 6716
		// (get) Token: 0x0600ACD7 RID: 44247 RVA: 0x001EADDE File Offset: 0x001E8FDE
		public Mesh Mesh
		{
			get
			{
				return this._mesh;
			}
		}

		// Token: 0x17001A3D RID: 6717
		// (get) Token: 0x0600ACD8 RID: 44248 RVA: 0x001EADE6 File Offset: 0x001E8FE6
		public Material ArrayMaterial
		{
			get
			{
				return this._arrayMaterial;
			}
		}

		// Token: 0x17001A3E RID: 6718
		// (get) Token: 0x0600ACD9 RID: 44249 RVA: 0x001EADEE File Offset: 0x001E8FEE
		public ImpostorVertex[] Vertices
		{
			get
			{
				return this._vertices;
			}
		}

		// Token: 0x17001A3F RID: 6719
		// (get) Token: 0x0600ACDA RID: 44250 RVA: 0x001EADF6 File Offset: 0x001E8FF6
		public ImpostorPropBlock[] ImpostorPropBlocks
		{
			get
			{
				return this._propBlocks;
			}
		}

		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x0600ACDB RID: 44251 RVA: 0x001EADFE File Offset: 0x001E8FFE
		public ImpostorBounds[] Bounds
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x0600ACDC RID: 44252 RVA: 0x00505340 File Offset: 0x00503540
		public static ResourceKey[] smethod_0(IReadOnlyCollection<ResourceKey> keys, IReadOnlyList<int> ids)
		{
			AmplifyImpostorsArray.Class2095 @class = new AmplifyImpostorsArray.Class2095();
			@class.ids = ids;
			if (keys == null || keys.Count == 0)
			{
				throw new InvalidDataException();
			}
			@class.failed = false;
			@class.index = 0;
			ResourceKey[] result = keys.Select(new Func<ResourceKey, ResourceKey>(@class.method_0)).Where(new Func<ResourceKey, bool>(AmplifyImpostorsArray.Class2094.class2094_0.method_0)).ToArray<ResourceKey>();
			if (@class.failed)
			{
				throw new InvalidDataException();
			}
			return result;
		}

		// Token: 0x0600ACDD RID: 44253 RVA: 0x005053C4 File Offset: 0x005035C4
		public static Task<ValueTuple<Texture[], DependencyGraphClass<IEasyBundle>.GClass1661>> smethod_1(IReadOnlyCollection<ResourceKey> keys, IReadOnlyList<int> ids)
		{
			AmplifyImpostorsArray.Struct790 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ValueTuple<Texture[], DependencyGraphClass<IEasyBundle>.GClass1661>>.Create();
			@struct.keys = keys;
			@struct.ids = ids;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmplifyImpostorsArray.Struct790>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600ACDE RID: 44254 RVA: 0x00505410 File Offset: 0x00503610
		[return: TupleElementNames(new string[]
		{
			null,
			null,
			"token"
		})]
		public static Task<ValueTuple<Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>> smethod_2(ResourceKey albedoKey, ResourceKey normalsKey)
		{
			AmplifyImpostorsArray.Struct791 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ValueTuple<Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>.Create();
			@struct.albedoKey = albedoKey;
			@struct.normalsKey = normalsKey;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmplifyImpostorsArray.Struct791>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600ACDF RID: 44255 RVA: 0x0050545C File Offset: 0x0050365C
		public static Texture2DArray smethod_3(IReadOnlyList<Texture> textures, string name)
		{
			Texture texture = textures[0];
			Texture2DArray texture2DArray = new Texture2DArray(texture.width, texture.height, textures.Count, TextureFormat.DXT5, true, false)
			{
				name = name,
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Repeat,
				anisoLevel = 1
			};
			for (int i = 0; i < textures.Count; i++)
			{
				Texture texture2 = textures[i];
				for (int j = 0; j < texture2.mipmapCount; j++)
				{
					Graphics.CopyTexture(texture2, 0, j, texture2DArray, i, j);
				}
			}
			return texture2DArray;
		}

		// Token: 0x0600ACE0 RID: 44256 RVA: 0x005054E8 File Offset: 0x005036E8
		public Material method_0([CanBeNull] Texture albedoArray = null, [CanBeNull] Texture normalsArray = null, [CanBeNull] Material template = null)
		{
			Material material2;
			if (!(template != null))
			{
				Material material = new Material(this.Shader);
				material.name = base.name;
				material2 = material;
				material.enableInstancing = true;
			}
			else
			{
				material2 = new Material(template);
			}
			Material material3 = material2;
			if (albedoArray != null)
			{
				material3.SetTexture(AmplifyImpostor.Property_AlbedoArray, albedoArray);
			}
			if (normalsArray != null)
			{
				material3.SetTexture(AmplifyImpostor.Property_NormalsArray, normalsArray);
			}
			material3.EnableKeyword("_HEMI_ON");
			if (Application.isPlaying)
			{
				material3.EnableKeyword("_WIND");
			}
			else
			{
				material3.DisableKeyword("_WIND");
			}
			return material3;
		}

		// Token: 0x0600ACE1 RID: 44257 RVA: 0x0050557C File Offset: 0x0050377C
		public static string smethod_4(ESeason season)
		{
			switch (season)
			{
			case ESeason.Summer:
				return string.Empty;
			case ESeason.Autumn:
			case ESeason.Winter:
			case ESeason.Spring:
				return "_" + season.ToString().ToLower();
			case ESeason.AutumnLate:
				return "_autumn_late";
			case ESeason.SpringEarly:
				return "_spring_early";
			default:
				throw new ArgumentOutOfRangeException("season", season, null);
			}
		}

		// Token: 0x0600ACE2 RID: 44258 RVA: 0x001EAE06 File Offset: 0x001E9006
		public static string smethod_5()
		{
			GInterface29 controller = Class443.Controller;
			return AmplifyImpostorsArray.smethod_4((controller != null) ? controller.Season : ESeason.Summer);
		}

		// Token: 0x0600ACE3 RID: 44259 RVA: 0x005055E8 File Offset: 0x005037E8
		public static IReadOnlyList<ResourceKey> smethod_6([NotNull] IReadOnlyList<ResourceKey> keys, [CanBeNull] string postfix)
		{
			if (string.IsNullOrEmpty(postfix))
			{
				return keys;
			}
			int count = keys.Count;
			ResourceKey[] array = new ResourceKey[count];
			for (int i = 0; i < count; i++)
			{
				ResourceKey resourceKey = keys[i];
				ResourceKey resourceKey2 = new ResourceKey
				{
					path = resourceKey.path + postfix,
					rcid = resourceKey.rcid + postfix
				};
				array[i] = resourceKey2;
				Debug.Log("winter resource path:" + resourceKey2.path + " rcid:" + resourceKey2.rcid);
			}
			return array;
		}

		// Token: 0x0600ACE4 RID: 44260 RVA: 0x00505674 File Offset: 0x00503874
		public static ValueTuple<ResourceKey, ResourceKey> smethod_7(ResourceKey albedo, ResourceKey normals, [CanBeNull] string postfix)
		{
			if (string.IsNullOrEmpty(postfix))
			{
				return new ValueTuple<ResourceKey, ResourceKey>(albedo, normals);
			}
			ResourceKey resourceKey = new ResourceKey
			{
				path = albedo.path + postfix,
				rcid = albedo.rcid + postfix
			};
			Debug.Log(string.Concat(new string[]
			{
				"season postfix:",
				postfix,
				" albedoKey resource path:",
				resourceKey.path,
				" rcid:",
				resourceKey.rcid
			}));
			ResourceKey resourceKey2 = new ResourceKey
			{
				path = normals.path + postfix,
				rcid = normals.rcid + postfix
			};
			Debug.Log(string.Concat(new string[]
			{
				"season postfix:",
				postfix,
				" normalsKey resource path:",
				resourceKey2.path,
				" rcid:",
				resourceKey2.rcid
			}));
			return new ValueTuple<ResourceKey, ResourceKey>(resourceKey, resourceKey2);
		}

		// Token: 0x0600ACE5 RID: 44261 RVA: 0x00505768 File Offset: 0x00503968
		[return: TupleElementNames(new string[]
		{
			null,
			null,
			null,
			"token"
		})]
		public Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>> method_1(IReadOnlyList<int> ids)
		{
			AmplifyImpostorsArray.Struct792 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>.Create();
			@struct.amplifyImpostorsArray_0 = this;
			@struct.ids = ids;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmplifyImpostorsArray.Struct792>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600ACE6 RID: 44262 RVA: 0x005057B4 File Offset: 0x005039B4
		[return: TupleElementNames(new string[]
		{
			null,
			null,
			null,
			"token"
		})]
		public Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>> method_2()
		{
			AmplifyImpostorsArray.Struct794 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>.Create();
			@struct.amplifyImpostorsArray_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmplifyImpostorsArray.Struct794>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600ACE7 RID: 44263 RVA: 0x005057F8 File Offset: 0x005039F8
		[return: TupleElementNames(new string[]
		{
			null,
			null,
			null,
			"token"
		})]
		public Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>> method_3()
		{
			AmplifyImpostorsArray.Struct793 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>.Create();
			@struct.amplifyImpostorsArray_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmplifyImpostorsArray.Struct793>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x04008B39 RID: 35641
		private static readonly Vector3 vector3_0 = new Vector3(0f, 0f, -1f);

		// Token: 0x04008B3A RID: 35642
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04008B3B RID: 35643
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x04008B3C RID: 35644
		public const int VERTEX_NUMBER = 8;

		// Token: 0x04008B3D RID: 35645
		private const string string_0 = "39addfe8385b88141953ea24c4e80e74";

		// Token: 0x04008B3E RID: 35646
		private const string string_1 = "9e2596aaa367fad40a6a4a54118f6622";

		// Token: 0x04008B3F RID: 35647
		[OdinSerialize]
		[HideInInspector]
		public ImpostorVertex[] _vertices;

		// Token: 0x04008B40 RID: 35648
		[OdinSerialize]
		[HideInInspector]
		public ImpostorPropBlock[] _propBlocks;

		// Token: 0x04008B41 RID: 35649
		[OdinSerialize]
		[HideInInspector]
		public ImpostorBounds[] _bounds;

		// Token: 0x04008B42 RID: 35650
		[OdinSerialize]
		[HideInInspector]
		public Mesh _mesh;

		// Token: 0x04008B43 RID: 35651
		[OdinSerialize]
		[HideInInspector]
		public Material _arrayMaterial;

		// Token: 0x04008B44 RID: 35652
		[SerializeField]
		public Shader Shader;

		// Token: 0x04008B45 RID: 35653
		[SerializeField]
		public ComputeShader CullingShader;

		// Token: 0x04008B46 RID: 35654
		[SerializeField]
		public ResourceKey[] AlbedoKeys;

		// Token: 0x04008B47 RID: 35655
		[SerializeField]
		public ResourceKey[] NormalsKeys;

		// Token: 0x04008B48 RID: 35656
		[SerializeField]
		public ResourceKey Albedo1Key;

		// Token: 0x04008B49 RID: 35657
		[SerializeField]
		public ResourceKey Normals1Key;

		// Token: 0x04008B4A RID: 35658
		[SerializeField]
		public ResourceKey Albedo2Key;

		// Token: 0x04008B4B RID: 35659
		[SerializeField]
		public ResourceKey Normals2Key;

		// Token: 0x02002EDE RID: 11998
		[CompilerGenerated]
		[Serializable]
		public class Class2094
		{
			// Token: 0x06013785 RID: 79749 RVA: 0x0024B6F0 File Offset: 0x002498F0
			public bool method_0(ResourceKey key)
			{
				return key != null;
			}

			// Token: 0x06013786 RID: 79750 RVA: 0x0024B6F9 File Offset: 0x002498F9
			public string method_1(ResourceKey key)
			{
				return key.path;
			}

			// Token: 0x04010376 RID: 66422
			public static readonly AmplifyImpostorsArray.Class2094 class2094_0 = new AmplifyImpostorsArray.Class2094();

			// Token: 0x04010377 RID: 66423
			public static Func<ResourceKey, bool> func_0;

			// Token: 0x04010378 RID: 66424
			public static Func<ResourceKey, string> func_1;
		}

		// Token: 0x02002EDF RID: 11999
		[CompilerGenerated]
		public class Class2095
		{
			// Token: 0x06013788 RID: 79752 RVA: 0x006CB580 File Offset: 0x006C9780
			public ResourceKey method_0(ResourceKey key)
			{
				if (key == null || string.IsNullOrEmpty(key.path))
				{
					Debug.LogError(string.Format("Can't get texture. Impostors array element[{0}]", this.index));
					this.failed = true;
					return null;
				}
				int num;
				if (this.ids[this.index] < 0)
				{
					num = this.index;
					this.index = num + 1;
					return null;
				}
				num = this.index;
				this.index = num + 1;
				return key;
			}

			// Token: 0x04010379 RID: 66425
			public int index;

			// Token: 0x0401037A RID: 66426
			public bool failed;

			// Token: 0x0401037B RID: 66427
			public IReadOnlyList<int> ids;
		}

		// Token: 0x02002EE0 RID: 12000
		[CompilerGenerated]
		public class Class2096
		{
			// Token: 0x0601378A RID: 79754 RVA: 0x0024B711 File Offset: 0x00249911
			public Texture method_0(ResourceKey key)
			{
				return this.assets.GetAsset(key);
			}

			// Token: 0x0401037C RID: 66428
			public IEasyAssets assets;
		}
	}
}
