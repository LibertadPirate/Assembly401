using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EFT.HealthSystem;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT
{
	// Token: 0x020012DC RID: 4828
	public class TestEffect : MonoBehaviour
	{
		// Token: 0x06009BED RID: 39917 RVA: 0x001DF65E File Offset: 0x001DD85E
		public float GetBloodlossValue()
		{
			return this._bloodlossHeadSlider.normalizedValue;
		}

		// Token: 0x06009BEE RID: 39918 RVA: 0x001DF66B File Offset: 0x001DD86B
		public float GetDehydrationValue()
		{
			return this._dehydrationSlider.normalizedValue;
		}

		// Token: 0x06009BEF RID: 39919 RVA: 0x001DF678 File Offset: 0x001DD878
		public float GetExhausionValue()
		{
			return this._exhaustionSlider.normalizedValue;
		}

		// Token: 0x06009BF0 RID: 39920 RVA: 0x001DF685 File Offset: 0x001DD885
		public float GetBreackPartValue()
		{
			return this._breackPartSlider.normalizedValue;
		}

		// Token: 0x06009BF1 RID: 39921 RVA: 0x004D3AC0 File Offset: 0x004D1CC0
		public void Start()
		{
			Player player = GClass870.FindUnityObjectsOfType<ClientPlayer>().First<ClientPlayer>();
			this.PlayerHealth = player.ActiveHealthController;
			this._bodyPartSlidersDict.Add(EBodyPart.Head, this._bloodlossHeadSlider);
		}

		// Token: 0x06009BF2 RID: 39922 RVA: 0x004D3AF8 File Offset: 0x004D1CF8
		public void OnEnable()
		{
			Player player = null;
			foreach (Player player2 in GClass870.FindUnityObjectsOfType<Player>())
			{
				if (player2.GetComponent<BotOwner>() == null)
				{
					player = player2;
				}
			}
			if (player != null)
			{
				this.PlayerHealth = player.ActiveHealthController;
			}
		}

		// Token: 0x06009BF3 RID: 39923 RVA: 0x004D3B44 File Offset: 0x004D1D44
		public void CloseAllButThis(Transform trans)
		{
			Transform[] array = new Transform[this.AreasParent.childCount];
			for (int i = 0; i < this.AreasParent.childCount; i++)
			{
				array[i] = this.AreasParent.GetChild(i);
			}
			foreach (Transform transform in array)
			{
				if (transform != trans && transform != this.ButtonParent)
				{
					transform.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x06009BF4 RID: 39924 RVA: 0x004D3BC4 File Offset: 0x004D1DC4
		public void Shoot()
		{
			TextMeshProUGUI[] componentsInChildren = this.ShootArea.GetComponentsInChildren<TextMeshProUGUI>();
			List<string> list = new List<string>();
			EBodyPart bodyPart = EBodyPart.Head;
			foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren)
			{
				if (textMeshProUGUI.transform.parent.GetComponent<Toggle>() != null && textMeshProUGUI.transform.parent.GetComponent<Toggle>().isOn)
				{
					list.Add(textMeshProUGUI.text);
				}
			}
			foreach (string text in list)
			{
				uint num = Class3645.smethod_0(text);
				if (num <= 1300964345U)
				{
					if (num != 129641964U)
					{
						if (num != 787944353U)
						{
							if (num == 1300964345U)
							{
								if (text == "Right leg")
								{
									bodyPart = EBodyPart.RightLeg;
								}
							}
						}
						else if (text == "Left hand")
						{
							bodyPart = EBodyPart.LeftArm;
						}
					}
					else if (text == "Left leg")
					{
						bodyPart = EBodyPart.LeftLeg;
					}
				}
				else if (num <= 2996251363U)
				{
					if (num != 1634889654U)
					{
						if (num == 2996251363U)
						{
							if (text == "Head")
							{
								bodyPart = EBodyPart.Head;
							}
						}
					}
					else if (text == "Right hand")
					{
						bodyPart = EBodyPart.RightArm;
					}
				}
				else if (num != 3646599052U)
				{
					if (num == 4139903152U)
					{
						if (text == "Stomatch")
						{
							bodyPart = EBodyPart.Stomach;
						}
					}
				}
				else if (text == "Breast")
				{
					bodyPart = EBodyPart.Chest;
				}
				int num2 = 0;
				try
				{
					num2 = int.Parse(this.ShootArea.GetComponentInChildren<TMP_InputField>().text);
				}
				catch (Exception)
				{
					Debug.Log("Enter the damage value");
				}
				this.PlayerHealth.ApplyDamage(bodyPart, (float)num2, GClass3051.UndefinedDamage);
			}
		}

		// Token: 0x06009BF5 RID: 39925 RVA: 0x004D3DC8 File Offset: 0x004D1FC8
		public void AddBloodloss()
		{
			TextMeshProUGUI[] componentsInChildren = this.BloodlossArea.GetComponentsInChildren<TextMeshProUGUI>();
			List<string> list = new List<string>();
			foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren)
			{
				if (textMeshProUGUI.transform.parent.GetComponent<Toggle>() != null && textMeshProUGUI.transform.parent.GetComponent<Toggle>().isOn)
				{
					list.Add(textMeshProUGUI.text);
				}
			}
		}

		// Token: 0x06009BF6 RID: 39926 RVA: 0x004D3E34 File Offset: 0x004D2034
		public void Fracture()
		{
			TextMeshProUGUI[] componentsInChildren = this.BreackPartArea.GetComponentsInChildren<TextMeshProUGUI>();
			string a = "";
			foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren)
			{
				if (textMeshProUGUI.transform.parent.GetComponent<Toggle>() != null && textMeshProUGUI.transform.parent.GetComponent<Toggle>().isOn)
				{
					a = textMeshProUGUI.text;
				}
			}
			if (a == "Left hand")
			{
				this.PlayerHealth.DoFracture(EBodyPart.LeftArm);
				return;
			}
			if (a == "Right hand")
			{
				this.PlayerHealth.DoFracture(EBodyPart.RightArm);
				return;
			}
			if (a == "Left leg")
			{
				this.PlayerHealth.DoFracture(EBodyPart.LeftLeg);
				return;
			}
			if (!(a == "Right leg"))
			{
				return;
			}
			this.PlayerHealth.DoFracture(EBodyPart.RightLeg);
		}

		// Token: 0x06009BF7 RID: 39927 RVA: 0x004D3F08 File Offset: 0x004D2108
		public void AddContusion()
		{
			int num = 0;
			try
			{
				num = int.Parse(this.ContusionArea.GetComponentInChildren<TMP_InputField>().text);
			}
			catch (Exception)
			{
				Debug.Log("Enter the time value");
			}
			Debug.Log(this.PlayerHealth.DamageCoeff);
			this.PlayerHealth.DoContusion((float)num, 1f);
		}

		// Token: 0x06009BF8 RID: 39928 RVA: 0x001DF692 File Offset: 0x001DD892
		public void PainOnOff()
		{
		}

		// Token: 0x06009BF9 RID: 39929 RVA: 0x004D3F74 File Offset: 0x004D2174
		public void ShootOnArmor()
		{
			int num = 0;
			try
			{
				num = int.Parse(this.ShootOnArmorArea.GetComponentInChildren<TMP_InputField>().text);
			}
			catch (Exception)
			{
				Debug.Log("Enter the damage value");
			}
			this.PlayerHealth.DoShootOnArmor((float)num);
		}

		// Token: 0x06009BFA RID: 39930 RVA: 0x004D3FC8 File Offset: 0x004D21C8
		public void SandInEye()
		{
			int num = 0;
			try
			{
				num = int.Parse(this.SandInEyeArea.GetComponentInChildren<TMP_InputField>().text);
			}
			catch (Exception)
			{
				Debug.Log("Enter the time value");
			}
			this.PlayerHealth.DoSandingScreen((float)num);
		}

		// Token: 0x06009BFB RID: 39931 RVA: 0x004D401C File Offset: 0x004D221C
		public void Disorient()
		{
			int num = 0;
			try
			{
				num = int.Parse(this.DisorientArea.GetComponentInChildren<TMP_InputField>().text);
			}
			catch (Exception)
			{
				Debug.Log("Enter the time value");
			}
			this.PlayerHealth.DoDisorientation((float)num);
		}

		// Token: 0x06009BFC RID: 39932 RVA: 0x001DF694 File Offset: 0x001DD894
		public void Intoxication()
		{
			if (this.ToxicationArea.GetComponentInChildren<Toggle>().isOn)
			{
				this.PlayerHealth.DoIntoxication();
			}
		}

		// Token: 0x06009BFD RID: 39933 RVA: 0x001DF6B4 File Offset: 0x001DD8B4
		public void Radiation()
		{
			if (this.RadiationArea.GetComponentInChildren<Toggle>().isOn)
			{
				this.PlayerHealth.DoRadExposure();
			}
		}

		// Token: 0x06009BFE RID: 39934 RVA: 0x001DF6D3 File Offset: 0x001DD8D3
		public void SetHydration()
		{
			if (this.HydraTionArea.GetComponentInChildren<Toggle>().isOn)
			{
				this.PlayerHealth.ChangeHydration(-100f);
				return;
			}
			this.PlayerHealth.ChangeHydration(100f);
		}

		// Token: 0x06009BFF RID: 39935 RVA: 0x001DF708 File Offset: 0x001DD908
		public void SetEnergySettings()
		{
		}

		// Token: 0x06009C00 RID: 39936 RVA: 0x001DF70A File Offset: 0x001DD90A
		public void Healing()
		{
		}

		// Token: 0x06009C01 RID: 39937 RVA: 0x004D4070 File Offset: 0x004D2270
		public void Load()
		{
			this.method_0();
			StreamReader streamReader = new StreamReader("C:\\Users\\Health.txt");
			this.PlayerHealth = streamReader.ReadToEnd().ParseJsonTo(Array.Empty<JsonConverter>());
		}

		// Token: 0x06009C02 RID: 39938 RVA: 0x004D40A8 File Offset: 0x004D22A8
		public bool method_0()
		{
			string a = "";
			foreach (TextMeshProUGUI textMeshProUGUI in this.WorkingState.GetComponentsInChildren<TextMeshProUGUI>())
			{
				if (textMeshProUGUI.transform.parent.GetComponent<Toggle>() != null && textMeshProUGUI.transform.parent.GetComponent<Toggle>().isOn)
				{
					a = textMeshProUGUI.text.ToString();
				}
			}
			if (!(a == "Online"))
			{
				if (a == "Offline")
				{
					TestEffect.IsOfflineMode = true;
				}
			}
			else
			{
				TestEffect.IsOfflineMode = false;
			}
			return TestEffect.IsOfflineMode;
		}

		// Token: 0x06009C03 RID: 39939 RVA: 0x001DF70C File Offset: 0x001DD90C
		public void Update()
		{
		}

		// Token: 0x04007E47 RID: 32327
		public static bool IsOfflineMode;

		// Token: 0x04007E48 RID: 32328
		public ActiveHealthController PlayerHealth;

		// Token: 0x04007E49 RID: 32329
		public Transform AreasParent;

		// Token: 0x04007E4A RID: 32330
		public Transform ButtonParent;

		// Token: 0x04007E4B RID: 32331
		public Transform ShootArea;

		// Token: 0x04007E4C RID: 32332
		public Transform BloodlossArea;

		// Token: 0x04007E4D RID: 32333
		public Transform BreackPartArea;

		// Token: 0x04007E4E RID: 32334
		public Transform ContusionArea;

		// Token: 0x04007E4F RID: 32335
		public Transform ShootOnArmorArea;

		// Token: 0x04007E50 RID: 32336
		public Transform SandInEyeArea;

		// Token: 0x04007E51 RID: 32337
		public Transform DisorientArea;

		// Token: 0x04007E52 RID: 32338
		public Transform StunArea;

		// Token: 0x04007E53 RID: 32339
		public Transform FlashArea;

		// Token: 0x04007E54 RID: 32340
		public Transform HydraTionArea;

		// Token: 0x04007E55 RID: 32341
		public Transform EnergyArea;

		// Token: 0x04007E56 RID: 32342
		public Transform HydrationSettings;

		// Token: 0x04007E57 RID: 32343
		public Transform EnergySettings;

		// Token: 0x04007E58 RID: 32344
		public Transform ToxicationArea;

		// Token: 0x04007E59 RID: 32345
		public Transform RadiationArea;

		// Token: 0x04007E5A RID: 32346
		public Transform HealingArea;

		// Token: 0x04007E5B RID: 32347
		public Transform CureBreackPartArea;

		// Token: 0x04007E5C RID: 32348
		public GameObject _currentEffectsText;

		// Token: 0x04007E5D RID: 32349
		public GameObject _destroyebleEffectsText;

		// Token: 0x04007E5E RID: 32350
		public GameObject _innerEffectsText;

		// Token: 0x04007E5F RID: 32351
		public GameObject Hydration;

		// Token: 0x04007E60 RID: 32352
		public GameObject Energy;

		// Token: 0x04007E61 RID: 32353
		public GameObject Head;

		// Token: 0x04007E62 RID: 32354
		public GameObject Breast;

		// Token: 0x04007E63 RID: 32355
		public GameObject Stomatch;

		// Token: 0x04007E64 RID: 32356
		public GameObject RightHand;

		// Token: 0x04007E65 RID: 32357
		public GameObject LeftHand;

		// Token: 0x04007E66 RID: 32358
		public GameObject RightLeg;

		// Token: 0x04007E67 RID: 32359
		public GameObject LeftLeg;

		// Token: 0x04007E68 RID: 32360
		public GameObject UseSpeed;

		// Token: 0x04007E69 RID: 32361
		public GameObject LootSpeed;

		// Token: 0x04007E6A RID: 32362
		public GameObject Precision;

		// Token: 0x04007E6B RID: 32363
		public GameObject WeaponGetSpeed;

		// Token: 0x04007E6C RID: 32364
		public GameObject ReloadSpeed;

		// Token: 0x04007E6D RID: 32365
		public GameObject Sense;

		// Token: 0x04007E6E RID: 32366
		public GameObject WalkSpeed;

		// Token: 0x04007E6F RID: 32367
		public GameObject WorkingState;

		// Token: 0x04007E70 RID: 32368
		public Slider _bloodlossHeadSlider;

		// Token: 0x04007E71 RID: 32369
		public Slider _dehydrationSlider;

		// Token: 0x04007E72 RID: 32370
		public Slider _exhaustionSlider;

		// Token: 0x04007E73 RID: 32371
		public Slider _breackPartSlider;

		// Token: 0x04007E74 RID: 32372
		[HideInInspector]
		public Dictionary<IEffect, float> _bloodlossEffectsDict = new Dictionary<IEffect, float>();

		// Token: 0x04007E75 RID: 32373
		[HideInInspector]
		public Dictionary<EBodyPart, Slider> _bodyPartSlidersDict = new Dictionary<EBodyPart, Slider>();

		// Token: 0x04007E76 RID: 32374
		private Dictionary<EBodyPart, List<IEffect>> dictionary_0;
	}
}
