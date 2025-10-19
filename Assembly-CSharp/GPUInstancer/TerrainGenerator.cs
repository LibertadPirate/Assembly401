using System;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	// Token: 0x02000C2C RID: 3116
	public class TerrainGenerator : MonoBehaviour
	{
		// Token: 0x06006075 RID: 24693 RVA: 0x00401188 File Offset: 0x003FF388
		public void Start()
		{
			this.method_2();
			if (this.FixedCamera)
			{
				this.FixedCamera.SetActive(true);
			}
			if (this.FpsController)
			{
				this.FpsController.SetActive(false);
			}
			this.int_1 = 0;
			this.vector3_0 = new Vector3((float)this.int_0, 0f, 0f);
			this.vector3_1 = new Vector3(0f, 0f, (float)(-(float)this.int_0));
			this.terrain_0 = new Terrain[9];
			this.AddTerrain();
		}

		// Token: 0x06006076 RID: 24694 RVA: 0x00401220 File Offset: 0x003FF420
		public void Update()
		{
			if (Input.GetKeyUp(KeyCode.Q))
			{
				this.AddTerrain();
			}
			if (Input.GetKeyUp(KeyCode.E))
			{
				this.RemoveTerrain();
			}
			if (Input.GetKeyUp(KeyCode.C))
			{
				this.method_4();
				this.bool_0 = !this.bool_0;
			}
			if (Input.GetKeyUp(KeyCode.U))
			{
				this.canvas_0.gameObject.SetActive(!this.canvas_0.gameObject.activeSelf);
			}
		}

		// Token: 0x06006077 RID: 24695 RVA: 0x001B85B3 File Offset: 0x001B67B3
		public void AddTerrain()
		{
			if (this.int_1 == 9)
			{
				return;
			}
			this.method_5();
			this.method_0(this.terrain_0[this.int_1]);
			this.int_1++;
			this.method_3();
		}

		// Token: 0x06006078 RID: 24696 RVA: 0x001B85ED File Offset: 0x001B67ED
		public void RemoveTerrain()
		{
			if (this.int_1 == 0)
			{
				return;
			}
			UnityEngine.Object.Destroy(this.terrain_0[this.int_1 - 1].gameObject);
			this.int_1--;
			this.method_3();
		}

		// Token: 0x06006079 RID: 24697 RVA: 0x00401298 File Offset: 0x003FF498
		public void method_0(Terrain terrain)
		{
			GPUInstancerDetailManager gpuinstancerDetailManager = terrain.gameObject.AddComponent<GPUInstancerDetailManager>();
			GClass1257.SetupManagerWithTerrain(gpuinstancerDetailManager, terrain);
			if (gpuinstancerDetailManager.prototypeList.Count > 0)
			{
				GPUInstancerDetailPrototype gpuinstancerDetailPrototype = (GPUInstancerDetailPrototype)gpuinstancerDetailManager.prototypeList[0];
				gpuinstancerDetailPrototype.detailHealthyColor = this.color_0;
				gpuinstancerDetailPrototype.detailDryColor = this.color_1;
				gpuinstancerDetailPrototype.noiseSpread = this.float_0;
				gpuinstancerDetailPrototype.ambientOcclusion = this.float_1;
				gpuinstancerDetailPrototype.gradientPower = this.float_2;
				gpuinstancerDetailPrototype.windIdleSway = this.float_3;
				gpuinstancerDetailPrototype.windWavesOn = this.bool_1;
				gpuinstancerDetailPrototype.windWaveTint = this.float_4;
				gpuinstancerDetailPrototype.windWaveSway = this.float_6;
				gpuinstancerDetailPrototype.windWaveTintColor = this.color_2;
				gpuinstancerDetailPrototype.isBillboard = this.bool_2;
				gpuinstancerDetailPrototype.useCrossQuads = this.bool_3;
				gpuinstancerDetailPrototype.quadCount = this.int_2;
				gpuinstancerDetailPrototype.billboardDistance = this.float_7;
				gpuinstancerDetailPrototype.detailScale = this.vector4_0;
				gpuinstancerDetailPrototype.isShadowCasting = this.bool_4;
				gpuinstancerDetailPrototype.isFrustumCulling = this.bool_5;
				gpuinstancerDetailPrototype.maxDistance = this.float_9;
			}
			GClass1257.InitializeGPUInstancer(gpuinstancerDetailManager, true);
		}

		// Token: 0x0600607A RID: 24698 RVA: 0x004013B8 File Offset: 0x003FF5B8
		public void method_1()
		{
			for (int i = 0; i < this.int_1; i++)
			{
				GPUInstancerDetailManager component = this.terrain_0[i].GetComponent<GPUInstancerDetailManager>();
				for (int j = 0; j < component.prototypeList.Count; j++)
				{
					GPUInstancerDetailPrototype gpuinstancerDetailPrototype = (GPUInstancerDetailPrototype)component.prototypeList[j];
					gpuinstancerDetailPrototype.detailHealthyColor = this.color_0;
					gpuinstancerDetailPrototype.detailDryColor = this.color_1;
					gpuinstancerDetailPrototype.noiseSpread = this.float_0;
					gpuinstancerDetailPrototype.ambientOcclusion = this.float_1;
					gpuinstancerDetailPrototype.gradientPower = this.float_2;
					gpuinstancerDetailPrototype.windIdleSway = this.float_3;
					gpuinstancerDetailPrototype.windWavesOn = this.bool_1;
					gpuinstancerDetailPrototype.windWaveTint = this.float_4;
					gpuinstancerDetailPrototype.windWaveSway = this.float_6;
					gpuinstancerDetailPrototype.windWaveTintColor = this.color_2;
					gpuinstancerDetailPrototype.isBillboard = (!this.bool_3 && this.bool_2);
					gpuinstancerDetailPrototype.useCrossQuads = this.bool_3;
					gpuinstancerDetailPrototype.quadCount = this.int_2;
					gpuinstancerDetailPrototype.billboardDistance = this.float_7;
					gpuinstancerDetailPrototype.detailScale = this.vector4_0;
					gpuinstancerDetailPrototype.isShadowCasting = this.bool_4;
					gpuinstancerDetailPrototype.isFrustumCulling = this.bool_5;
					gpuinstancerDetailPrototype.maxDistance = this.float_9;
				}
				GClass1257.UpdateDetailInstances(component, true);
			}
		}

		// Token: 0x0600607B RID: 24699 RVA: 0x00401500 File Offset: 0x003FF700
		public void ReInitializeManagers()
		{
			for (int i = 0; i < this.int_1; i++)
			{
				GClass1257.InitializeGPUInstancer(this.terrain_0[i].GetComponent<GPUInstancerDetailManager>(), true);
			}
		}

		// Token: 0x0600607C RID: 24700 RVA: 0x00401534 File Offset: 0x003FF734
		public void method_2()
		{
			this.canvas_0 = GameObject.Find("Canvas").GetComponent<Canvas>();
			this.selectable_0 = GameObject.Find("AddTerrainButton").GetComponent<Selectable>();
			this.selectable_1 = GameObject.Find("RemoveTerrainButton").GetComponent<Selectable>();
			this.text_0 = GameObject.Find("HelpDescriptionText").GetComponent<Text>();
			this.text_1 = GameObject.Find("HelpDescriptionTitleText").GetComponent<Text>();
			this.image_0 = GameObject.Find("HealthyColorPicker").transform.GetChild(0).GetComponent<Image>();
			GameObject.Find("HealthyColorPicker").GetComponent<ColorPicker>().Color = this.color_0;
			GameObject.Find("HealthyColorPicker").GetComponent<ColorPicker>().SetOnValueChangeCallback(new Action(this.UpdateDetailSettings));
			this.image_1 = GameObject.Find("DryColorPicker").transform.GetChild(0).GetComponent<Image>();
			GameObject.Find("DryColorPicker").GetComponent<ColorPicker>().Color = this.color_1;
			GameObject.Find("DryColorPicker").GetComponent<ColorPicker>().SetOnValueChangeCallback(new Action(this.UpdateDetailSettings));
			this.slider_0 = GameObject.Find("NoiseSpreadSlider").GetComponent<Slider>();
			this.slider_1 = GameObject.Find("AmbientOcclusionSlider").GetComponent<Slider>();
			this.slider_2 = GameObject.Find("GradientPowerSlider").GetComponent<Slider>();
			this.slider_3 = GameObject.Find("WindIdleSwaySlider").GetComponent<Slider>();
			this.toggle_0 = GameObject.Find("WindWavesToggle").GetComponent<Toggle>();
			this.slider_4 = GameObject.Find("WindWavesTintSlider").GetComponent<Slider>();
			this.slider_5 = GameObject.Find("WindWavesSizeSlider").GetComponent<Slider>();
			this.slider_6 = GameObject.Find("WindWavesSwaySlider").GetComponent<Slider>();
			this.image_2 = GameObject.Find("WindWavesTintColorPicker").transform.GetChild(0).GetComponent<Image>();
			GameObject.Find("WindWavesTintColorPicker").GetComponent<ColorPicker>().Color = this.color_2;
			GameObject.Find("WindWavesTintColorPicker").GetComponent<ColorPicker>().SetOnValueChangeCallback(new Action(this.UpdateDetailSettings));
			this.toggle_1 = GameObject.Find("BillboardToggle").GetComponent<Toggle>();
			this.toggle_2 = GameObject.Find("CrossQuadsToggle").GetComponent<Toggle>();
			this.slider_7 = GameObject.Find("CrossQuadsCountSlider").GetComponent<Slider>();
			this.slider_8 = GameObject.Find("CrossQuadsBillboardDistanceSlider").GetComponent<Slider>();
			this.inputField_0 = GameObject.Find("ScaleMinimumWidthInput").GetComponent<InputField>();
			this.inputField_1 = GameObject.Find("ScaleMaximumWidthInput").GetComponent<InputField>();
			this.inputField_2 = GameObject.Find("ScaleMinimumHeightInput").GetComponent<InputField>();
			this.inputField_3 = GameObject.Find("ScaleMaximumHeightInput").GetComponent<InputField>();
			this.toggle_3 = GameObject.Find("ShadowCastingToggle").GetComponent<Toggle>();
			this.toggle_4 = GameObject.Find("FrustumCullingToggle").GetComponent<Toggle>();
			this.slider_9 = GameObject.Find("FrustumOffsetSlider").GetComponent<Slider>();
			this.slider_10 = GameObject.Find("MaxDistanceSlider").GetComponent<Slider>();
		}

		// Token: 0x0600607D RID: 24701 RVA: 0x0040185C File Offset: 0x003FFA5C
		public void UpdateDetailSettings()
		{
			this.color_0 = this.image_0.color;
			this.color_1 = this.image_1.color;
			this.float_0 = this.slider_0.value;
			this.float_1 = this.slider_1.value;
			this.float_2 = this.slider_2.value;
			this.float_3 = this.slider_3.value;
			this.bool_1 = this.toggle_0.isOn;
			this.float_4 = this.slider_4.value;
			this.float_5 = this.slider_5.value;
			this.float_6 = this.slider_6.value;
			this.color_2 = this.image_2.color;
			this.bool_2 = (!this.toggle_2.isOn && this.toggle_1.isOn);
			this.toggle_1.isOn = this.bool_2;
			this.bool_3 = this.toggle_2.isOn;
			this.int_2 = (int)this.slider_7.value;
			this.float_7 = this.slider_8.value;
			if (!float.TryParse(this.inputField_0.text, out this.vector4_0.x))
			{
				this.vector4_0.x = 1f;
				this.inputField_0.text = "1.0";
			}
			if (!float.TryParse(this.inputField_1.text, out this.vector4_0.y))
			{
				this.vector4_0.y = 1f;
				this.inputField_1.text = "1.0";
			}
			if (!float.TryParse(this.inputField_2.text, out this.vector4_0.z))
			{
				this.vector4_0.z = 1f;
				this.inputField_2.text = "1.0";
			}
			if (!float.TryParse(this.inputField_3.text, out this.vector4_0.w))
			{
				this.vector4_0.w = 1f;
				this.inputField_3.text = "1.0";
			}
			this.bool_4 = this.toggle_3.isOn;
			this.bool_5 = this.toggle_4.isOn;
			this.float_8 = this.slider_9.value;
			this.float_9 = this.slider_10.value;
			this.method_1();
		}

		// Token: 0x0600607E RID: 24702 RVA: 0x00401AC8 File Offset: 0x003FFCC8
		public void ShowHelpDescription(Text itemTitle)
		{
			this.text_1.text = itemTitle.text;
			string text = itemTitle.text;
			uint num = Class3645.smethod_0(text);
			if (num <= 1743262317U)
			{
				if (num <= 219126802U)
				{
					if (num <= 154768752U)
					{
						if (num != 5515769U)
						{
							if (num != 154768752U)
							{
								return;
							}
							if (!(text == "Gradient Power"))
							{
								return;
							}
							this.text_0.text = TerrainGenerator.HELPTEXT_gradientPower;
							return;
						}
						else
						{
							if (!(text == "Wind Waves Tint Color"))
							{
								return;
							}
							this.text_0.text = TerrainGenerator.HELPTEXT_windWaveTintColor;
							return;
						}
					}
					else if (num != 159681588U)
					{
						if (num != 178565150U)
						{
							if (num != 219126802U)
							{
								return;
							}
							if (!(text == "Wind Waves Tint"))
							{
								return;
							}
							this.text_0.text = TerrainGenerator.HELPTEXT_windWaveTint;
							return;
						}
						else
						{
							if (!(text == "Ambient Occlusion"))
							{
								return;
							}
							this.text_0.text = TerrainGenerator.HELPTEXT_ambientOcclusion;
							return;
						}
					}
					else
					{
						if (!(text == "Noise Spread"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_noiseSpread;
						return;
					}
				}
				else if (num <= 1195358637U)
				{
					if (num != 676498961U)
					{
						if (num != 1195358637U)
						{
							return;
						}
						if (!(text == "Dry Color"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_detailDryColor;
						return;
					}
					else
					{
						if (!(text == "Scale"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_detailScale;
						return;
					}
				}
				else if (num != 1239456949U)
				{
					if (num != 1555381858U)
					{
						if (num != 1743262317U)
						{
							return;
						}
						if (!(text == "Cross Quad Count"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_quadCount;
						return;
					}
					else
					{
						if (!(text == "Wind Vector"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_windVector;
						return;
					}
				}
				else
				{
					if (!(text == "Wind Idle Sway"))
					{
						return;
					}
					this.text_0.text = TerrainGenerator.HELPTEXT_windIdleSway;
					return;
				}
			}
			else if (num <= 2802141700U)
			{
				if (num <= 1799054852U)
				{
					if (num != 1789134789U)
					{
						if (num != 1799054852U)
						{
							return;
						}
						if (!(text == "Frustum Offset"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_frustumOffset;
						return;
					}
					else
					{
						if (!(text == "Wind Waves"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_windWavesOn;
						return;
					}
				}
				else if (num != 1997187254U)
				{
					if (num != 2090033114U)
					{
						if (num != 2802141700U)
						{
							return;
						}
						if (!(text == "Billboard"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_isBillboard;
						return;
					}
					else
					{
						if (!(text == "Max Render Distance"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_maxDetailDistance;
						return;
					}
				}
				else
				{
					if (!(text == "Wind Waves Size"))
					{
						return;
					}
					this.text_0.text = TerrainGenerator.HELPTEXT_windWaveSize;
					return;
				}
			}
			else if (num <= 3157479340U)
			{
				if (num != 2820061190U)
				{
					if (num != 3045790633U)
					{
						if (num != 3157479340U)
						{
							return;
						}
						if (!(text == "Shadow Casting"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_isShadowCasting;
						return;
					}
					else
					{
						if (!(text == "Healthy Color"))
						{
							return;
						}
						this.text_0.text = TerrainGenerator.HELPTEXT_detailHealthyColor;
						return;
					}
				}
				else
				{
					if (!(text == "(GPU) Furstum Culling"))
					{
						return;
					}
					this.text_0.text = TerrainGenerator.HELPTEXT_isFrustumCulling;
					return;
				}
			}
			else if (num != 3876160651U)
			{
				if (num != 4102596883U)
				{
					if (num != 4108190592U)
					{
						return;
					}
					if (!(text == "CQ Billboard Dist."))
					{
						return;
					}
					this.text_1.text = "Cross Quad Billboard Distance";
					this.text_0.text = TerrainGenerator.HELPTEXT_billboardDistance;
					return;
				}
				else
				{
					if (!(text == "Wind Waves Sway"))
					{
						return;
					}
					this.text_0.text = TerrainGenerator.HELPTEXT_windWaveSway;
					return;
				}
			}
			else
			{
				if (!(text == "Cross Quads"))
				{
					return;
				}
				this.text_0.text = TerrainGenerator.HELPTEXT_crossQuads;
				return;
			}
		}

		// Token: 0x0600607F RID: 24703 RVA: 0x001B8625 File Offset: 0x001B6825
		public void HideHelpDescription()
		{
			this.text_1.text = "Description";
			this.text_0.text = "This scene is intended to act as a tutorial and to showcase how to use GPU Instancer's terrain detail system to add, remove and modify instanced detail prototypes at runtime.\n\nCheck the \"TerrainGenerator.cs\" in this scene for details.\n\nHover over a setting's title to see it's description here.";
		}

		// Token: 0x06006080 RID: 24704 RVA: 0x001B8647 File Offset: 0x001B6847
		public void method_3()
		{
			this.selectable_0.interactable = (this.int_1 < 9);
			this.selectable_1.interactable = (this.int_1 > 0);
		}

		// Token: 0x06006081 RID: 24705 RVA: 0x00401E80 File Offset: 0x00400080
		public void method_4()
		{
			if (this.FpsController && this.FixedCamera)
			{
				this.FpsController.SetActive(this.bool_0);
				this.FixedCamera.SetActive(!this.bool_0);
				GPUInstancerDetailManager[] array = UnityEngine.Object.FindObjectsOfType<GPUInstancerDetailManager>();
				for (int i = 0; i < array.Length; i++)
				{
					GClass1257.SetCamera(this.bool_0 ? this.FpsController.GetComponentInChildren<Camera>() : this.FixedCamera.GetComponentInChildren<Camera>());
				}
				if (!this.bool_0)
				{
					Cursor.lockState = CursorLockMode.None;
					Cursor.visible = true;
				}
				return;
			}
		}

		// Token: 0x06006082 RID: 24706 RVA: 0x00401F20 File Offset: 0x00400120
		public void method_5()
		{
			SplatPrototype[] array = new SplatPrototype[]
			{
				new SplatPrototype()
			};
			array[0].texture = this.groundTexture;
			DetailPrototype[] array2 = new DetailPrototype[]
			{
				new DetailPrototype()
			};
			array2[0].prototypeTexture = this.detailTexture;
			array2[0].renderMode = DetailRenderMode.GrassBillboard;
			Vector3 position = Vector3.zero + this.vector3_0 * (float)(this.int_1 % 3) + this.vector3_1 * (float)Mathf.FloorToInt((float)this.int_1 / 3f);
			this.terrain_0[this.int_1] = this.method_6(position, this.int_0, (float)this.int_0 / 2f, 16, 16, array, array2);
			this.terrain_0[this.int_1].transform.SetParent(base.transform);
			this.method_9(this.terrain_0[this.int_1]);
		}

		// Token: 0x06006083 RID: 24707 RVA: 0x00402010 File Offset: 0x00400210
		public Terrain method_6(Vector3 position, int terrainSize, float terrainHeight, int baseTextureResolution = 16, int detailResolutionPerPatch = 16, SplatPrototype[] splatPrototypes = null, DetailPrototype[] detailPrototypes = null)
		{
			GameObject gameObject = new GameObject("GenratedTerrain");
			gameObject.transform.position = position;
			Terrain terrain = gameObject.AddComponent<Terrain>();
			TerrainCollider terrainCollider = gameObject.AddComponent<TerrainCollider>();
			TerrainData terrainData = this.method_7(terrainSize, terrainHeight, baseTextureResolution, detailResolutionPerPatch, splatPrototypes, detailPrototypes);
			terrainCollider.terrainData = terrainData;
			terrain.terrainData = terrainData;
			return terrain;
		}

		// Token: 0x06006084 RID: 24708 RVA: 0x00402060 File Offset: 0x00400260
		public TerrainData method_7(int terrainSize, float terrainHeight, int baseTextureResolution = 16, int detailResolutionPerPatch = 16, SplatPrototype[] splatPrototypes = null, DetailPrototype[] detailPrototypes = null)
		{
			TerrainData terrainData = new TerrainData();
			terrainData.heightmapResolution = terrainSize + 1;
			terrainData.baseMapResolution = baseTextureResolution;
			terrainData.alphamapResolution = terrainSize;
			terrainData.SetDetailResolution(terrainSize, detailResolutionPerPatch);
			terrainData.terrainLayers = this.method_8(splatPrototypes);
			terrainData.detailPrototypes = detailPrototypes;
			terrainData.size = new Vector3((float)terrainSize, terrainHeight, (float)terrainSize);
			return terrainData;
		}

		// Token: 0x06006085 RID: 24709 RVA: 0x004020B8 File Offset: 0x004002B8
		public TerrainLayer[] method_8(SplatPrototype[] splatPrototypes)
		{
			if (splatPrototypes == null)
			{
				return null;
			}
			TerrainLayer[] array = new TerrainLayer[splatPrototypes.Length];
			for (int i = 0; i < splatPrototypes.Length; i++)
			{
				array[i] = new TerrainLayer
				{
					diffuseTexture = splatPrototypes[i].texture,
					normalMapTexture = splatPrototypes[i].normalMap
				};
			}
			return array;
		}

		// Token: 0x06006086 RID: 24710 RVA: 0x00402108 File Offset: 0x00400308
		public void method_9(Terrain terrain)
		{
			int[,] array = new int[terrain.terrainData.detailResolution, terrain.terrainData.detailResolution];
			for (int i = 0; i < terrain.terrainData.detailPrototypes.Length; i++)
			{
				for (int j = 0; j < terrain.terrainData.detailResolution; j++)
				{
					for (int k = 0; k < terrain.terrainData.detailResolution; k++)
					{
						array[j, k] = UnityEngine.Random.Range(4, 8);
					}
				}
				terrain.terrainData.SetDetailLayer(0, 0, i, array);
			}
			terrain.detailObjectDistance = 250f;
		}

		// Token: 0x040054BF RID: 21695
		public Texture2D groundTexture;

		// Token: 0x040054C0 RID: 21696
		public Texture2D detailTexture;

		// Token: 0x040054C1 RID: 21697
		public GameObject FpsController;

		// Token: 0x040054C2 RID: 21698
		public GameObject FixedCamera;

		// Token: 0x040054C3 RID: 21699
		private int int_0 = 32;

		// Token: 0x040054C4 RID: 21700
		private int int_1;

		// Token: 0x040054C5 RID: 21701
		private Vector3 vector3_0;

		// Token: 0x040054C6 RID: 21702
		private Vector3 vector3_1;

		// Token: 0x040054C7 RID: 21703
		private Terrain[] terrain_0;

		// Token: 0x040054C8 RID: 21704
		private bool bool_0 = true;

		// Token: 0x040054C9 RID: 21705
		private Color color_0 = new Color(0.263f, 0.976f, 0.165f, 1f);

		// Token: 0x040054CA RID: 21706
		private Color color_1 = new Color(0.804f, 0.737f, 0.102f, 1f);

		// Token: 0x040054CB RID: 21707
		private float float_0 = 0.2f;

		// Token: 0x040054CC RID: 21708
		private float float_1 = 0.5f;

		// Token: 0x040054CD RID: 21709
		private float float_2 = 0.5f;

		// Token: 0x040054CE RID: 21710
		private float float_3 = 0.6f;

		// Token: 0x040054CF RID: 21711
		private bool bool_1;

		// Token: 0x040054D0 RID: 21712
		private float float_4 = 0.5f;

		// Token: 0x040054D1 RID: 21713
		private float float_5 = 0.5f;

		// Token: 0x040054D2 RID: 21714
		private float float_6 = 0.5f;

		// Token: 0x040054D3 RID: 21715
		private Color color_2 = new Color(0.627451f, 0.32156864f, 0.1764706f, 1f);

		// Token: 0x040054D4 RID: 21716
		private bool bool_2 = true;

		// Token: 0x040054D5 RID: 21717
		private bool bool_3;

		// Token: 0x040054D6 RID: 21718
		private int int_2 = 2;

		// Token: 0x040054D7 RID: 21719
		private float float_7 = 50f;

		// Token: 0x040054D8 RID: 21720
		private Vector4 vector4_0 = new Vector4(0.5f, 3f, 0.5f, 3f);

		// Token: 0x040054D9 RID: 21721
		private bool bool_4;

		// Token: 0x040054DA RID: 21722
		private bool bool_5 = true;

		// Token: 0x040054DB RID: 21723
		private float float_8 = 0.2f;

		// Token: 0x040054DC RID: 21724
		private float float_9 = 250f;

		// Token: 0x040054DD RID: 21725
		private Image image_0;

		// Token: 0x040054DE RID: 21726
		private Image image_1;

		// Token: 0x040054DF RID: 21727
		private Slider slider_0;

		// Token: 0x040054E0 RID: 21728
		private Slider slider_1;

		// Token: 0x040054E1 RID: 21729
		private Slider slider_2;

		// Token: 0x040054E2 RID: 21730
		private Slider slider_3;

		// Token: 0x040054E3 RID: 21731
		private Toggle toggle_0;

		// Token: 0x040054E4 RID: 21732
		private Slider slider_4;

		// Token: 0x040054E5 RID: 21733
		private Slider slider_5;

		// Token: 0x040054E6 RID: 21734
		private Slider slider_6;

		// Token: 0x040054E7 RID: 21735
		private Image image_2;

		// Token: 0x040054E8 RID: 21736
		private Toggle toggle_1;

		// Token: 0x040054E9 RID: 21737
		private Toggle toggle_2;

		// Token: 0x040054EA RID: 21738
		private Slider slider_7;

		// Token: 0x040054EB RID: 21739
		private Slider slider_8;

		// Token: 0x040054EC RID: 21740
		private InputField inputField_0;

		// Token: 0x040054ED RID: 21741
		private InputField inputField_1;

		// Token: 0x040054EE RID: 21742
		private InputField inputField_2;

		// Token: 0x040054EF RID: 21743
		private InputField inputField_3;

		// Token: 0x040054F0 RID: 21744
		private Toggle toggle_3;

		// Token: 0x040054F1 RID: 21745
		private Toggle toggle_4;

		// Token: 0x040054F2 RID: 21746
		private Slider slider_9;

		// Token: 0x040054F3 RID: 21747
		private Slider slider_10;

		// Token: 0x040054F4 RID: 21748
		private Text text_0;

		// Token: 0x040054F5 RID: 21749
		private Text text_1;

		// Token: 0x040054F6 RID: 21750
		private Selectable selectable_0;

		// Token: 0x040054F7 RID: 21751
		private Selectable selectable_1;

		// Token: 0x040054F8 RID: 21752
		private Canvas canvas_0;

		// Token: 0x040054F9 RID: 21753
		public static readonly string HELPTEXT_detailHealthyColor = "\"Healthy\" color of the the Healthy / Dry noise variation for the prototypes that use the \"GPUInstancer\\Foliage\" shader. This corresponds to the \"Healhy Color\" property of the detail prototypes in the Unity terrain. The Healthy / Dry noise texture can be changed globally (terrain specific) for all detail prototypes that use the \"GPUInstancer\\Foliage\" shader from the \"Healthy/Dry Noise Texture\" property of the detail manager.";

		// Token: 0x040054FA RID: 21754
		public static readonly string HELPTEXT_detailDryColor = "\"Dry\" color of the the Healthy / Dry noise variation for the prototypes that use the \"GPUInstancer\\Foliage\" shader. This corresponds to the \"Dry Color\" property of the detail prototypes in the Unity terrain. The Healthy / Dry noise texture can be changed globally (terrain specific) for all detail prototypes that use the \"GPUInstancer\\Foliage\" shader from the \"Healthy/Dry Noise Texture\" property of the detail manager.";

		// Token: 0x040054FB RID: 21755
		public static readonly string HELPTEXT_noiseSpread = "The \"Noise Spread\" property specifies the size of the \"Healthy\" and \"Dry\" patches for the Detail Prototypes that use the \"GPUInstancer\\Foliage\" shader. This corresponds to the \"Noise Spread\" propety of the detail prototypes in the Unity terrain. A higher number results in smaller patches. The Healthy / Dry noise texture can be changed globally (terrain specific) for all detail prototypes that use the \"GPUInstancer\\Foliage\" shader from the \"Healthy/Dry Noise Texture\" property of the detail manager.";

		// Token: 0x040054FC RID: 21756
		public static readonly string HELPTEXT_ambientOcclusion = "The amount of \"Ambient Occlusion\" to apply to the objects that use the \"GPUInstancer\\Foliage\" shader.";

		// Token: 0x040054FD RID: 21757
		public static readonly string HELPTEXT_gradientPower = "\"GPUInstancer\\Foliage\" shader provides an option to darken the lower regions of the mesh that uses it. This results in a more realistic look for foliage. You can set the amount of this darkening effect with the \"Gradient Power\" property, or turn it off completly by setting the slider to zero.";

		// Token: 0x040054FE RID: 21758
		public static readonly string HELPTEXT_windIdleSway = "\"Wind Idle Sway\" specifies the amount of idle wind animation for the detail prototypes that use the \"GPUInstancer\\Foliage\" shader. This is the wind animation that occurs where wind waves are not present. Turning the slider down to zero disables this idle wind animation.";

		// Token: 0x040054FF RID: 21759
		public static readonly string HELPTEXT_windWavesOn = "The \"Wind Waves\" toggle specifies whether there will be wind waves for the detail prototypes that use the \"GPUInstancer\\Foliage\" shader. The normals texture that is used to calculate winds can be changed globally (terrain specific) for all detail prototypes that use the \"GPUInstancer\\Foliage\" shader from the \"Wind Wave Normal Texture\" property of the detail manager. ";

		// Token: 0x04005500 RID: 21760
		public static readonly string HELPTEXT_windWaveTintColor = "\"Wind Wave Tint Color\" is a shader property that acts similar to the \"Grass Tint\" property of the Unity terrain, except it applies on a per-prototype basis. This color applies to the \"Wind Wave Tint\" properties of all the objects that use the \"GPUInstancer\\Foliage\" shader.";

		// Token: 0x04005501 RID: 21761
		public static readonly string HELPTEXT_windWaveSize = "\"Wind Wave Size\" specifies the size of the wind waves for the detail prototypes that use the \"GPUInstancer\\Foliage\" shader.";

		// Token: 0x04005502 RID: 21762
		public static readonly string HELPTEXT_windWaveSway = "\"Wind Wave Sway\" specifies the amount of wind animation that is applied by the wind waves for the detail prototypes that use the \"GPUInstancer\\Foliage\" shader. This is the wind animation that occurs in addition to the idle wind animation. Turning the slider down to zero disables this extra wave animation.";

		// Token: 0x04005503 RID: 21763
		public static readonly string HELPTEXT_windWaveTint = "\"Wind Wave Tint\" specifies how much the \"Wind Wave Tint\" color applies to the wind wave effect for the detail prototypes that use the \"GPUInstancer\\Foliage\" shader. Turning the slider down to zero disables wind wave coloring.";

		// Token: 0x04005504 RID: 21764
		public static readonly string HELPTEXT_isBillboard = "If \"Billboard\" is enabled, the generated mesh for this prototype will be billboarded. Note that billboarding will turn off automatically if cross quads are enabled.";

		// Token: 0x04005505 RID: 21765
		public static readonly string HELPTEXT_crossQuads = "If \"Cross Quads\" is enabled, a mesh with multiple quads will be generated for this detail texture (instead of a single quad or billboard). The generated quads will be equiangular to each other. Cross quadding means more polygons for a given prototype, so turning this off will increase performance if there will be a huge number of instances of this detail prototype.";

		// Token: 0x04005506 RID: 21766
		public static readonly string HELPTEXT_quadCount = "\"Cross Quad Count\" defines the number of generated equiangular quads for this detail texture. Using less quads will increase performance (especially where there will be a huge number of instances of this prototype).";

		// Token: 0x04005507 RID: 21767
		public static readonly string HELPTEXT_billboardDistance = "When Cross Quads is enabled, \"Cross Quad Billboard Distance\" specifies the distance from the selected camera where the objects will be drawn as billboards to increase performance further. This is useful beacause at a certain distance, the difference between a multiple quad mesh and a billboard is barely visible. The value used here is similar to the screenRelativeTransitionHeight property of Unity LOD groups.";

		// Token: 0x04005508 RID: 21768
		public static readonly string HELPTEXT_detailScale = "\"Detail Scale\" can be used to set a range for the instance sizes for detail prototypes. For the texture type detail prototypes, this range applies to the \"Healthy / Dry Noise Texture\" property of the detail manager. The values here correspond to the width and height values for the detail prototypes in the Unity terrain. \nX: Minimum Width - Y: Maximum Width\nZ: Minimum Height - W: Maximum Height";

		// Token: 0x04005509 RID: 21769
		public static readonly string HELPTEXT_isShadowCasting = "The \"Shadow Casting\" toggle specifies whether the object will cast shadows or not. Shadow casting requires extra shadow passes in the shader resulting in additional rendering operations. GPU Instancer uses various techniques that boost the performance of these operations, but turning shadow casting off completely will increase performance.";

		// Token: 0x0400550A RID: 21770
		public static readonly string HELPTEXT_isFrustumCulling = "The \"Frustum Culling\" toggle specifies whether the objects that are not in the selected camera's view frustum will be rendered or not. If enabled, GPU Instancer will not render the objects that are outside the selected camera's view frustum. This will increase performance. It is recommended to turn frustum culling on unless there are multiple cameras rendering the scene at the same time.";

		// Token: 0x0400550B RID: 21771
		public static readonly string HELPTEXT_frustumOffset = "\"Frustum Offset\" defines the size of the area around the camera frustum planes within which objects will be rendered while frustum culling is enabled. GPU Instancer does frustum culling on the GPU which provides a performance boost. However, if there is a performance hit (usually while rendering an extreme amount of objects), and if the camera is moving very fast, rendering can lag behind camera movement. This could result in some objects not being rendered around the frustum edges. This offset expands the calculated frustum area so that the renderer can keep up.";

		// Token: 0x0400550C RID: 21772
		public static readonly string HELPTEXT_maxDetailDistance = "\"Max Detail Distance\" defines the maximum distance from the camera within which the terrain details will be rendered. Details that are farther than the specified distance will not be visible. Note that this setting can also be limited globally (terrain specific) by the \"Max distance\" property of the detail manager itself.";

		// Token: 0x0400550D RID: 21773
		public static readonly string HELPTEXT_windVector = "The \"Wind Vector\" specifies the [X, Z] vector (world axis) of the wind for all the prototypes (terrain specific) that use the \"GPUInstancer\\Foliage\" shader. This vector supplies both direction and magnitude information for wind.";
	}
}
