using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Map
{
	// Token: 0x020020D6 RID: 8406
	public class SimplePocketMap : UIElement
	{
		// Token: 0x17002B71 RID: 11121
		// (get) Token: 0x060106F9 RID: 67321 RVA: 0x0022B003 File Offset: 0x00229203
		// (set) Token: 0x060106FA RID: 67322 RVA: 0x0022B00B File Offset: 0x0022920B
		public bool Shown { get; set; }

		// Token: 0x060106FB RID: 67323 RVA: 0x0022B014 File Offset: 0x00229214
		public virtual void Awake()
		{
			this._scrollRect.onValueChanged.AddListener(delegate(Vector2 arg)
			{
				this.CheckTilesForUpdate();
			});
		}

		// Token: 0x060106FC RID: 67324 RVA: 0x0062C538 File Offset: 0x0062A738
		public virtual void Show(MapComponent map)
		{
			this.Map = map;
			base.ShowGameObject();
			this.LoadConfig(this.Map.ConfigPathStr);
			this.Shown = true;
			this._loader.SetActive(true);
			this._bundleLoader = new GClass3958(this._bundlePath);
			this._bundleLoader.BundleReceived += this.BundleLoaded;
			this._bundleLoader.RequestBundle(1);
		}

		// Token: 0x060106FD RID: 67325 RVA: 0x0022B032 File Offset: 0x00229232
		public void BundleLoaded(PocketMapConfig config)
		{
			if (this._bundleLoader == null)
			{
				return;
			}
			this._bundleLoader.BundleReceived -= this.BundleLoaded;
			this._pocketMapConfig = config;
			this.ShowOnPath(this.Map.ConfigPathStr);
		}

		// Token: 0x060106FE RID: 67326 RVA: 0x0062C5AC File Offset: 0x0062A7AC
		public void ShowOnPath(string path)
		{
			base.ShowGameObject();
			this._loader.SetActive(false);
			int num = Mathf.CeilToInt(this.MapSize.x / this._tileSize.x);
			int num2 = Mathf.CeilToInt(this.MapSize.y / this._tileSize.y);
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					PocketMapTile pocketMapTile = UnityEngine.Object.Instantiate<PocketMapTile>(this._pocketMapTile, this._tilesContainer);
					Transform transform = pocketMapTile.transform;
					transform.position = Vector3.one;
					transform.localScale = Vector3.one;
					transform.SetSiblingIndex(0);
					this.Tiles.Add(pocketMapTile);
					pocketMapTile.Init(this._tileScaleVariants, this._tileSize, string.Format("{0}_{1}x{2}", this._pocketMapTile.name, j, i), j, i, this._bundleLoader);
					((RectTransform)transform).anchoredPosition3D = new Vector3((float)j * this._tileSize.x, (float)(-(float)i) * this._tileSize.y);
				}
			}
			base.transform.localPosition = Vector3.zero;
			this.CheckTilesForUpdate();
		}

		// Token: 0x060106FF RID: 67327 RVA: 0x0062C6EC File Offset: 0x0062A8EC
		public void CheckTilesForUpdate()
		{
			foreach (PocketMapTile pocketMapTile in this.Tiles)
			{
				pocketMapTile.CheckForUpdate();
			}
		}

		// Token: 0x06010700 RID: 67328 RVA: 0x0062C740 File Offset: 0x0062A940
		public void LoadConfig(string configRelativePath)
		{
			TextAsset textAsset = CacheResourcesPopAbstractClass.Pop<TextAsset>(configRelativePath);
			if (textAsset == null)
			{
				return;
			}
			SimplePocketMap.JsonMapConfig jsonMapConfig = textAsset.text.ParseJsonTo(Array.Empty<JsonConverter>());
			this.MapSize = new Vector2((float)jsonMapConfig.mapSizeX, (float)jsonMapConfig.mapSizeY);
			((RectTransform)base.transform).sizeDelta = this.MapSize;
			this._tileSize = new Vector2((float)jsonMapConfig.tileSizeX, (float)jsonMapConfig.tileSizeY);
			this._bundlePath = jsonMapConfig.bundlePath;
			this._tileScaleVariants.Clear();
			int scaledVariantsCount = jsonMapConfig.scaledVariantsCount;
			int num = 1;
			for (int i = 0; i < scaledVariantsCount; i++)
			{
				this._tileScaleVariants.Add(num);
				num *= 2;
			}
			this._tileScaleVariants.Sort((int x, int y) => y - x);
		}

		// Token: 0x06010701 RID: 67329 RVA: 0x0062C824 File Offset: 0x0062AA24
		public override void Close()
		{
			this.UnloadMapBundle();
			foreach (PocketMapTile pocketMapTile in this.Tiles)
			{
				UnityEngine.Object.Destroy(pocketMapTile.gameObject);
			}
			this.Tiles.Clear();
			this.Shown = false;
			base.Close();
		}

		// Token: 0x06010702 RID: 67330 RVA: 0x0022B06C File Offset: 0x0022926C
		public void UnloadMapBundle()
		{
			this._pocketMapConfig = null;
			if (this._bundleLoader != null)
			{
				this._bundleLoader.UnloadMapBundle();
				this._bundleLoader = null;
			}
		}

		// Token: 0x0400CAA2 RID: 51874
		[SerializeField]
		private ScrollRect _scrollRect;

		// Token: 0x0400CAA3 RID: 51875
		[SerializeField]
		private PocketMapTile _pocketMapTile;

		// Token: 0x0400CAA4 RID: 51876
		[SerializeField]
		private RectTransform _tilesContainer;

		// Token: 0x0400CAA5 RID: 51877
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400CAA7 RID: 51879
		protected MapComponent Map;

		// Token: 0x0400CAA8 RID: 51880
		protected Vector2 MapSize;

		// Token: 0x0400CAA9 RID: 51881
		private Vector2 _tileSize;

		// Token: 0x0400CAAA RID: 51882
		private string _bundlePath;

		// Token: 0x0400CAAB RID: 51883
		private PocketMapConfig _pocketMapConfig;

		// Token: 0x0400CAAC RID: 51884
		protected readonly List<PocketMapTile> Tiles = new List<PocketMapTile>();

		// Token: 0x0400CAAD RID: 51885
		private readonly List<int> _tileScaleVariants = new List<int>();

		// Token: 0x0400CAAE RID: 51886
		private GClass3958 _bundleLoader;

		// Token: 0x0200384E RID: 14414
		public class JsonMapConfig
		{
			// Token: 0x0401237B RID: 74619
			public string bundlePath;

			// Token: 0x0401237C RID: 74620
			public int mapSizeX;

			// Token: 0x0401237D RID: 74621
			public int mapSizeY;

			// Token: 0x0401237E RID: 74622
			public int tileSizeX;

			// Token: 0x0401237F RID: 74623
			public int tileSizeY;

			// Token: 0x04012380 RID: 74624
			public int scaledVariantsCount;
		}

		// Token: 0x0200384F RID: 14415
		[CompilerGenerated]
		[Serializable]
		public class Class3512
		{
			// Token: 0x0601577F RID: 87935 RVA: 0x00261A90 File Offset: 0x0025FC90
			public int <LoadConfig>b__22_0(int x, int y)
			{
				return y - x;
			}

			// Token: 0x04012381 RID: 74625
			public static readonly SimplePocketMap.Class3512 class3512_0 = new SimplePocketMap.Class3512();

			// Token: 0x04012382 RID: 74626
			public static Comparison<int> comparison_0;
		}
	}
}
