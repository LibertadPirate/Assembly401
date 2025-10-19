using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using UnityEngine;

// Token: 0x02000500 RID: 1280
[Serializable]
public class PatrolWay : MonoBehaviour
{
	// Token: 0x17000731 RID: 1841
	// (get) Token: 0x06002A52 RID: 10834 RVA: 0x00192C71 File Offset: 0x00190E71
	public int MaxPersons
	{
		get
		{
			return this._maxPersons;
		}
	}

	// Token: 0x17000732 RID: 1842
	// (get) Token: 0x06002A53 RID: 10835 RVA: 0x003203C4 File Offset: 0x0031E5C4
	public Vector3 Vector3_0
	{
		get
		{
			Vector3 a = Vector3.zero;
			for (int i = 0; i < this.Points.Count; i++)
			{
				PatrolPoint patrolPoint = this.Points[i];
				a += patrolPoint.position;
			}
			return a / (float)this.Points.Count;
		}
	}

	// Token: 0x06002A54 RID: 10836 RVA: 0x0032041C File Offset: 0x0031E61C
	public void InitPoints()
	{
		foreach (PatrolPoint patrolPoint in this.Points)
		{
			patrolPoint.SetWay(this);
		}
	}

	// Token: 0x06002A55 RID: 10837 RVA: 0x00320470 File Offset: 0x0031E670
	public void EditorInitPoints()
	{
		List<PatrolPoint> list = new List<PatrolPoint>();
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.activeInHierarchy)
			{
				PatrolPoint component = transform.GetComponent<PatrolPoint>();
				if (component != null)
				{
					if (component.Id == 0)
					{
						component.Id = Guid.NewGuid().GetHashCode();
					}
					list.Add(component);
				}
			}
		}
		this.Points = list.ToList<PatrolPoint>();
		if (this.PatrolType == PatrolType.reserved)
		{
			int count = this.Points.Count;
		}
	}

	// Token: 0x06002A56 RID: 10838 RVA: 0x00192C79 File Offset: 0x00190E79
	public void RemoveMe(BotOwner owner)
	{
		this._users.Remove(owner);
	}

	// Token: 0x06002A57 RID: 10839 RVA: 0x00192C88 File Offset: 0x00190E88
	public void AddUser(BotOwner owner)
	{
		if (this._users.Contains(owner))
		{
			return;
		}
		this._users.Add(owner);
	}

	// Token: 0x06002A58 RID: 10840 RVA: 0x00192CA6 File Offset: 0x00190EA6
	public bool HaveFreeSpace()
	{
		return this.MaxPersons <= 0 || this._users.Count < this.MaxPersons;
	}

	// Token: 0x06002A59 RID: 10841 RVA: 0x00320534 File Offset: 0x0031E734
	public bool HaveFreeSpace(BotOwner exeptBot)
	{
		if (this.MaxPersons <= 0)
		{
			return true;
		}
		int num;
		if (this._users.Contains(exeptBot))
		{
			num = this._users.Count - 1;
		}
		else
		{
			num = this._users.Count;
		}
		return num < this.MaxPersons;
	}

	// Token: 0x06002A5A RID: 10842 RVA: 0x00192CC6 File Offset: 0x00190EC6
	public int UsersCount()
	{
		return this._users.Count;
	}

	// Token: 0x06002A5B RID: 10843 RVA: 0x00320580 File Offset: 0x0031E780
	public string AllUsersDebugIdInfo()
	{
		string text = "";
		foreach (BotOwner botOwner in this._users)
		{
			text = text + " " + botOwner.Id.ToString();
		}
		return text;
	}

	// Token: 0x06002A5C RID: 10844 RVA: 0x003205F0 File Offset: 0x0031E7F0
	public string AllUsersDebugIdInfoRole()
	{
		string text = "";
		foreach (BotOwner botOwner in this._users)
		{
			text = text + " " + botOwner.Profile.Info.Settings.Role.ToString();
		}
		return text;
	}

	// Token: 0x06002A5D RID: 10845 RVA: 0x00320670 File Offset: 0x0031E870
	public bool IsCloseToSelect(BotOwner owner, float closeToSelectReservWay)
	{
		float num = closeToSelectReservWay * closeToSelectReservWay;
		return (owner.Position - this.Vector3_0).sqrMagnitude < num;
	}

	// Token: 0x06002A5E RID: 10846 RVA: 0x00192CD3 File Offset: 0x00190ED3
	public virtual string SuitableData()
	{
		return "Base way. All fine";
	}

	// Token: 0x06002A5F RID: 10847 RVA: 0x00192CDA File Offset: 0x00190EDA
	public virtual bool Suitable(BotOwner bot, IGetProfileData data)
	{
		return false;
	}

	// Token: 0x06002A60 RID: 10848 RVA: 0x00192CDD File Offset: 0x00190EDD
	public bool CanBeUsedByRole(WildSpawnType settingsRole)
	{
		return true;
	}

	// Token: 0x040021C8 RID: 8648
	public PatrolType PatrolType;

	// Token: 0x040021C9 RID: 8649
	public List<PatrolPoint> Points = new List<PatrolPoint>();

	// Token: 0x040021CA RID: 8650
	[SerializeField]
	private int _maxPersons = -1;

	// Token: 0x040021CB RID: 8651
	private HashSet<BotOwner> _users = new HashSet<BotOwner>();

	// Token: 0x040021CC RID: 8652
	public float CoefSubPoints = 1f;
}
