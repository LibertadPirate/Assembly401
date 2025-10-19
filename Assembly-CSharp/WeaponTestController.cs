using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000773 RID: 1907
[Serializable]
public class WeaponTestController : MonoBehaviour
{
	// Token: 0x06003F6C RID: 16236 RVA: 0x00369F4C File Offset: 0x0036814C
	public void Start()
	{
		for (int i = 0; i < 10; i++)
		{
			try
			{
				string layerName = this.Animator.GetLayerName(i);
				if (string.IsNullOrEmpty(layerName))
				{
					break;
				}
				this.LayerIntDict.Add(layerName, i);
			}
			catch (Exception)
			{
			}
		}
	}

	// Token: 0x06003F6D RID: 16237 RVA: 0x00369FA0 File Offset: 0x003681A0
	public int method_0(string name)
	{
		int result = 0;
		this.LayerIntDict.TryGetValue(name, out result);
		return result;
	}

	// Token: 0x06003F6E RID: 16238 RVA: 0x001A1C58 File Offset: 0x0019FE58
	public void OnEnable()
	{
		this.IdleTime = 0f;
	}

	// Token: 0x06003F6F RID: 16239 RVA: 0x00369FC0 File Offset: 0x003681C0
	public void FiringBullet()
	{
		Debug.Log("firing a bullet");
		base.StartCoroutine(this.method_1("FiringBullet", 0.01f));
		this.Animator.SetFloat("ShellsInWeapon", this.Animator.GetFloat("ShellsInWeapon") + 1f);
	}

	// Token: 0x06003F70 RID: 16240 RVA: 0x0036A014 File Offset: 0x00368214
	public void DelAmmoChamber()
	{
		Debug.Log("deleting ammo from chamber");
		base.StartCoroutine(this.method_1("DelAmmoChamber", 0.01f));
		this.Animator.SetFloat("AmmoInChamber", this.Animator.GetFloat("AmmoInChamber") - 1f);
	}

	// Token: 0x06003F71 RID: 16241 RVA: 0x001A1C65 File Offset: 0x0019FE65
	public void ShellEject()
	{
		Debug.Log("ejecting shell");
		base.StartCoroutine(this.method_1("ShellEject", 0.01f));
	}

	// Token: 0x06003F72 RID: 16242 RVA: 0x0036A068 File Offset: 0x00368268
	public void DelAmmoFromMag()
	{
		Debug.Log("deleting ammo from mag");
		base.StartCoroutine(this.method_1("DelAmmoFromMag", 0.01f));
		this.Animator.SetFloat("AmmoInMag", this.Animator.GetFloat("AmmoInMag") - 1f);
	}

	// Token: 0x06003F73 RID: 16243 RVA: 0x0036A0BC File Offset: 0x003682BC
	public void AddAmmoInChamber()
	{
		Debug.Log("adding ammo in chamber");
		base.StartCoroutine(this.method_1("AddAmmoInChamber", 0.01f));
		this.Animator.SetFloat("AmmoInChamber", this.Animator.GetFloat("AmmoInChamber") + 1f);
	}

	// Token: 0x06003F74 RID: 16244 RVA: 0x001A1C88 File Offset: 0x0019FE88
	public void OnBoltCatch()
	{
		Debug.Log("setting on bolt catch");
		base.StartCoroutine(this.method_1("OnBoltCatch", 0.1f));
		this.Animator.SetBool("BoltCatch", true);
	}

	// Token: 0x06003F75 RID: 16245 RVA: 0x001A1CBC File Offset: 0x0019FEBC
	public void OffBoltCatch()
	{
		Debug.Log("disabling bolt catch");
		base.StartCoroutine(this.method_1("OffBoltCatch", 0.1f));
		this.Animator.SetBool("BoltCatch", false);
	}

	// Token: 0x06003F76 RID: 16246 RVA: 0x0036A110 File Offset: 0x00368310
	public void FiremodeSwitch()
	{
		Debug.Log("setting to firemode 1");
		base.StartCoroutine(this.method_1("SetFiremode1", 0.01f));
		this.FireMode = (float)(((int)this.FireMode + 1) % this.FireModes);
		this.Animator.SetFloat("Firemode", this.FireMode);
	}

	// Token: 0x06003F77 RID: 16247 RVA: 0x0036A16C File Offset: 0x0036836C
	public void MagOut()
	{
		Debug.Log("removing magazine");
		base.StartCoroutine(this.method_1("MagOut", 0.01f));
		this.Animator.SetFloat("AmmoInMag", 0f);
		this.Animator.SetBool("MagInWeapon", false);
	}

	// Token: 0x06003F78 RID: 16248 RVA: 0x0036A1C0 File Offset: 0x003683C0
	public void MagIn()
	{
		Debug.Log("inserting magazine");
		base.StartCoroutine(this.method_1("MagIn", 0.01f));
		this.Animator.SetFloat("AmmoInMag", 10f);
		this.Animator.SetBool("MagInWeapon", true);
	}

	// Token: 0x06003F79 RID: 16249 RVA: 0x001A1CF0 File Offset: 0x0019FEF0
	public void Arm()
	{
		Debug.Log("arming weapon");
		base.StartCoroutine(this.method_1("Arm", 0.01f));
		this.Animator.SetBool("Armed", true);
	}

	// Token: 0x06003F7A RID: 16250 RVA: 0x001A1D24 File Offset: 0x0019FF24
	public void Disarm()
	{
		Debug.Log("disarming weapon");
		base.StartCoroutine(this.method_1("Disarm", 0.01f));
		this.Animator.SetBool("Armed", false);
	}

	// Token: 0x06003F7B RID: 16251 RVA: 0x001A1D58 File Offset: 0x0019FF58
	public void MisfireOff()
	{
		Debug.Log("removing misfiring ammo");
		base.StartCoroutine(this.method_1("MisfireOff", 0.01f));
		this.Animator.SetBool("Misfire", false);
	}

	// Token: 0x06003F7C RID: 16252 RVA: 0x0036A214 File Offset: 0x00368414
	public void AddAmmoInMag()
	{
		Debug.Log("adding ammo to magazine");
		base.StartCoroutine(this.method_1("AddAmmoInMag", 0.01f));
		this.Animator.SetFloat("AmmoInMag", this.Animator.GetFloat("AmmoInMag") + 1f);
	}

	// Token: 0x06003F7D RID: 16253 RVA: 0x001A1D8C File Offset: 0x0019FF8C
	public void MagSwapEnd()
	{
		Debug.Log("ending mag swap");
		base.StartCoroutine(this.method_1("MagSwapEnd", 0.01f));
		this.Animator.SetBool("MagSwap", false);
	}

	// Token: 0x06003F7E RID: 16254 RVA: 0x001A1DC0 File Offset: 0x0019FFC0
	public void RemoveShell()
	{
		Debug.Log("removing shell");
		this.Animator.SetFloat("ShellsInWeapon", this.Animator.GetFloat("ShellsInWeapon") - 1f);
	}

	// Token: 0x06003F7F RID: 16255 RVA: 0x001A1DF2 File Offset: 0x0019FFF2
	public void NullShell()
	{
		Debug.Log("adding shell");
		this.Animator.SetFloat("ShellsInWeapon", 0f);
	}

	// Token: 0x06003F80 RID: 16256 RVA: 0x001A1E13 File Offset: 0x001A0013
	public IEnumerator method_1(string name, float time)
	{
		WeaponTestController.Class548 @class = new WeaponTestController.Class548(0);
		@class.weaponTestController_0 = this;
		@class.name = name;
		@class.time = time;
		return @class;
	}

	// Token: 0x06003F81 RID: 16257 RVA: 0x0036A268 File Offset: 0x00368468
	public void Update()
	{
		if (this.Animator.GetBool("BoltCatch"))
		{
			this.Animator.SetLayerWeight(2, 1f);
		}
		else
		{
			this.Animator.SetLayerWeight(2, 0f);
		}
		if (!this.Animator.GetBool("Armed"))
		{
			this.Animator.SetLayerWeight(this.method_0("Hammer"), 1f);
		}
		else
		{
			this.Animator.SetLayerWeight(this.method_0("Hammer"), 0f);
		}
		bool flag;
		if (this.FireMode == 0f)
		{
			flag = Input.GetKey(KeyCode.Mouse0);
		}
		else
		{
			flag = Input.GetKeyDown(KeyCode.Mouse0);
		}
		if (flag)
		{
			this.Animator.SetBool("Fire", true);
		}
		else
		{
			this.Animator.SetBool("Fire", false);
		}
		if (Input.GetKey(KeyCode.Keypad7))
		{
			this.Animator.SetBool("MagInFromInv", true);
		}
		else
		{
			this.Animator.SetBool("MagInFromInv", false);
		}
		if (Input.GetKey(KeyCode.Keypad8))
		{
			this.Animator.SetBool("MagOutFromInv", true);
		}
		else
		{
			this.Animator.SetBool("MagOutFromInv", false);
		}
		if (Input.GetKeyDown(KeyCode.P))
		{
			if (this.AmmoInChamber > 0f)
			{
				this.Animator.SetBool("Misfire", true);
			}
		}
		else
		{
			this.Animator.SetBool("Misfire", false);
		}
		if (Input.GetKeyDown(KeyCode.X))
		{
			this.FiremodeSwitch();
		}
		this.Animator.SetBool("Reload", Input.GetKeyDown(KeyCode.R));
		this.Animator.SetBool("FiremodeSwitch", Input.GetKeyDown(KeyCode.X));
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			this.MagTypeNew = (this.MagTypeNew + 1) % this.MagTypes;
			this.Animator.SetInteger("MagTypeNew", this.MagTypeNew);
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			this.MagTypeOld = (this.MagTypeOld + 1) % this.MagTypes;
			this.Animator.SetInteger("MagTypeOld", this.MagTypeOld);
		}
		this.Animator.SetBool("ReloadFast", Input.GetKeyDown(KeyCode.T));
		if (Input.GetKeyDown(KeyCode.Y))
		{
			this.Animator.SetBool("LoadOne", true);
		}
		else
		{
			this.Animator.SetBool("LoadOne", false);
		}
		this.Animator.SetBool("Look", Input.GetKeyDown(KeyCode.L));
		this.Animator.SetBool("Inventory", this.inv);
		if (Input.GetKeyDown(KeyCode.I))
		{
			this.inv = !this.inv;
		}
		this.Animator.SetBool("GoMele", Input.GetKeyDown(KeyCode.B));
		this.Animator.SetBool("QuickFire", Input.GetKeyDown(KeyCode.V));
		if (Input.GetKey(KeyCode.Mouse1))
		{
			Debug.Log("MOUSE2");
			this.CurrentAltFire++;
			if (this.CurrentAltFire < 0)
			{
				this.CurrentAltFire = 0;
			}
			if (this.CurrentAltFire >= this.AltFireVars.Count)
			{
				this.CurrentAltFire = 0;
			}
			if (this.AltFireVars.Count > 0)
			{
				this.Animator.SetBool("AltFire", true);
				this.Animator.SetInteger("AltFireVar", this.AltFireVars[this.CurrentAltFire]);
			}
		}
		else
		{
			this.Animator.SetBool("AltFire", false);
		}
		AnimatorStateInfo currentAnimatorStateInfo = this.Animator.GetCurrentAnimatorStateInfo(1);
		this.IdleTime += Time.deltaTime;
		if (!currentAnimatorStateInfo.IsName("IDLE"))
		{
			this.IdleTime = 0f;
		}
		if (this.IdleTime > this.IdleTimeMax)
		{
			this.IdleTime = 0f;
			this.IdleRandomValue = (float)Mathf.RoundToInt(UnityEngine.Random.Range(this.IdleRandomMin, this.IdleRandomMax + 1f));
			this.Animator.SetFloat("IdleVar", this.IdleRandomValue);
			this.Animator.SetTrigger("IdleTime");
		}
		this.Animator.SetBool("MagFull", (int)this.Animator.GetFloat("AmmoInMag") >= this.Animator.GetInteger("MagAmmoMax"));
		if (Math.Abs(Input.mouseScrollDelta.y) >= 1E-45f)
		{
			this.Animator.SetBool("Active", !this.Animator.GetBool("Active"));
		}
	}

	// Token: 0x040033A6 RID: 13222
	public Animator Animator;

	// Token: 0x040033A7 RID: 13223
	public bool Active;

	// Token: 0x040033A8 RID: 13224
	public float AmmoInChamber = 1f;

	// Token: 0x040033A9 RID: 13225
	public float AmmoInMag = 30f;

	// Token: 0x040033AA RID: 13226
	public bool MagInWeapon = true;

	// Token: 0x040033AB RID: 13227
	public bool Inventory;

	// Token: 0x040033AC RID: 13228
	public float Idle = 1f;

	// Token: 0x040033AD RID: 13229
	public bool Fire;

	// Token: 0x040033AE RID: 13230
	public int FireModes = 2;

	// Token: 0x040033AF RID: 13231
	private float FireMode;

	// Token: 0x040033B0 RID: 13232
	private int MagTypeOld;

	// Token: 0x040033B1 RID: 13233
	public int MagTypes = 3;

	// Token: 0x040033B2 RID: 13234
	private int MagTypeNew;

	// Token: 0x040033B3 RID: 13235
	private bool inv;

	// Token: 0x040033B4 RID: 13236
	public float IdleTime;

	// Token: 0x040033B5 RID: 13237
	public float IdleTimeMax = 30f;

	// Token: 0x040033B6 RID: 13238
	public float IdleRandomValue;

	// Token: 0x040033B7 RID: 13239
	public float IdleRandomMin;

	// Token: 0x040033B8 RID: 13240
	public float IdleRandomMax = 3f;

	// Token: 0x040033B9 RID: 13241
	public List<int> AltFireVars = new List<int>();

	// Token: 0x040033BA RID: 13242
	public int CurrentAltFire;

	// Token: 0x040033BB RID: 13243
	protected Dictionary<string, int> LayerIntDict = new Dictionary<string, int>();
}
