using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x0200055C RID: 1372
public abstract class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviourSingleton<T>
{
	// Token: 0x17000797 RID: 1943
	// (get) Token: 0x06002C85 RID: 11397 RVA: 0x0019449D File Offset: 0x0019269D
	public static T Instance
	{
		get
		{
			return Singleton<T>.Instance;
		}
	}

	// Token: 0x17000798 RID: 1944
	// (get) Token: 0x06002C86 RID: 11398 RVA: 0x001944A4 File Offset: 0x001926A4
	public static bool Instantiated
	{
		get
		{
			return Singleton<T>.Instantiated;
		}
	}

	// Token: 0x06002C87 RID: 11399 RVA: 0x001944AB File Offset: 0x001926AB
	public virtual void Awake()
	{
		Singleton<T>.Create((T)((object)this));
	}

	// Token: 0x06002C88 RID: 11400 RVA: 0x001944B8 File Offset: 0x001926B8
	public virtual void OnDestroy()
	{
		Singleton<T>.TryRelease((T)((object)this));
	}

	// Token: 0x06002C89 RID: 11401 RVA: 0x001944C6 File Offset: 0x001926C6
	public static bool Exist(out T component)
	{
		if (MonoBehaviourSingleton<T>.Instantiated)
		{
			component = MonoBehaviourSingleton<T>.Instance;
			return true;
		}
		component = default(T);
		return false;
	}

	// Token: 0x06002C8A RID: 11402 RVA: 0x001944E4 File Offset: 0x001926E4
	public MonoBehaviourSingleton()
	{
	}
}
