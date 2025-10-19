using System;

// Token: 0x020004C7 RID: 1223
[Serializable]
public class BotGlobasHearingSettings
{
	// Token: 0x06002913 RID: 10515 RVA: 0x00191F78 File Offset: 0x00190178
	public void Update()
	{
	}

	// Token: 0x04001F5F RID: 8031
	[GAttribute4("Если вытрелить рядом с ботом когда он ничем не обеспокоен с дистанции меньше Х то он начнет паниковать")]
	public float BOT_CLOSE_PANIC_DIST = 15f;

	// Token: 0x04001F60 RID: 8032
	[GAttribute4("Шанс услышать простой звук")]
	public float CHANCE_TO_HEAR_SIMPLE_SOUND_0_1 = 0.5f;

	// Token: 0x04001F61 RID: 8033
	[GAttribute4("Коэфицент точности восприятия звука от не опасных звуков - больше - точнее")]
	public float DISPERSION_COEF = 1.6f;

	// Token: 0x04001F62 RID: 8034
	[GAttribute4("Коэфицент точности восприятия звука от опасных звуков - больше - точнее")]
	public float DISPERSION_COEF_GUN = 40.6f;

	// Token: 0x04001F63 RID: 8035
	[GAttribute4("Ближе этой дистанции простой звук слышен всегда")]
	public float CLOSE_DIST = 6f;

	// Token: 0x04001F64 RID: 8036
	[GAttribute4("Дальше эой дистанции простой звук не слышен всегда")]
	public float FAR_DIST = 30f;

	// Token: 0x04001F65 RID: 8037
	[GAttribute4("Угл При котором выстрел считается произведенным в бота")]
	public float SOUND_DIR_DEEFREE = 30f;

	// Token: 0x04001F66 RID: 8038
	[GAttribute4("")]
	public float DIST_PLACE_TO_FIND_POINT = 70f;

	// Token: 0x04001F67 RID: 8039
	[GAttribute4("")]
	public float DEAD_BODY_SOUND_RAD = 30f;

	// Token: 0x04001F68 RID: 8040
	[GAttribute4("Когда юот смотрит на слух. Он убдет оборачиватся только на \"опасные\" точки.")]
	public bool LOOK_ONLY_DANGER;

	// Token: 0x04001F69 RID: 8041
	[GAttribute4("")]
	public float RESET_TIMER_DIST = 17f;

	// Token: 0x04001F6A RID: 8042
	[GAttribute4("Задержка для слуха когда бот в мирном режиме.")]
	public float HEAR_DELAY_WHEN_PEACE = 0.5f;

	// Token: 0x04001F6B RID: 8043
	[GAttribute4("Задержка для слуха когда бот в режиме подозрения.")]
	public float HEAR_DELAY_WHEN_HAVE_SMT = 0.3f;

	// Token: 0x04001F6C RID: 8044
	[GAttribute4("Через сколько секунд после пропадния врага из вида бот входит в режим карауливания")]
	public float LOOK_ONLY_DANGER_DELTA = 15f;

	// Token: 0x04001F6D RID: 8045
	[GAttribute4("Если бот почуствовал выстрел с дистанции боле Х то бот скажет \"снайпер\"")]
	public float ENEMY_SNIPER_SHOOT_DIST = 100f;
}
