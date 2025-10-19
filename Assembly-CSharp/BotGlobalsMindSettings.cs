using System;
using EFT;

// Token: 0x020004C8 RID: 1224
[Serializable]
public class BotGlobalsMindSettings
{
	// Token: 0x06002915 RID: 10517 RVA: 0x0031A584 File Offset: 0x00318784
	public BotGlobalsMindSettings()
	{
		this.Update();
	}

	// Token: 0x06002916 RID: 10518 RVA: 0x0031A9D0 File Offset: 0x00318BD0
	public void Update()
	{
		this.MAX_AGGRO_BOT_DIST_SQR = this.MAX_AGGRO_BOT_DIST * this.MAX_AGGRO_BOT_DIST;
		if (this.DEFAULT_BEAR_BEHAVIOUR.HasFlag(EWarnBehaviour.AlwaysEnemies))
		{
			this.DEFAULT_BEAR_BEHAVIOUR |= EWarnBehaviour.Warn;
		}
		if (this.DEFAULT_SAVAGE_BEHAVIOUR.HasFlag(EWarnBehaviour.AlwaysEnemies))
		{
			this.DEFAULT_SAVAGE_BEHAVIOUR |= EWarnBehaviour.Warn;
		}
		if (this.DEFAULT_USEC_BEHAVIOUR.HasFlag(EWarnBehaviour.AlwaysEnemies))
		{
			this.DEFAULT_USEC_BEHAVIOUR |= EWarnBehaviour.Warn;
		}
	}

	// Token: 0x04001F6E RID: 8046
	[GAttribute4("Должен ли бот игнорировать урон от гранат")]
	public bool GRENADE_DAMAGE_IGNORE;

	// Token: 0x04001F6F RID: 8047
	[GAttribute4("Мин число выстрелов наугад по позиции откуда велся огонь с близкого расстония")]
	public int MIN_SHOOTS_TIME = 2;

	// Token: 0x04001F70 RID: 8048
	[GAttribute4("Маккс число выстрелов наугад по позиции откуда велся огонь с близкого расстония")]
	public int MAX_SHOOTS_TIME = 4;

	// Token: 0x04001F71 RID: 8049
	[GAttribute4("Бот сможет напугатся только через это время после пропадения из поля последнего замеченного врага")]
	public float TIME_TO_RUN_TO_COVER_CAUSE_SHOOT_SEC = 15f;

	// Token: 0x04001F72 RID: 8050
	[GAttribute4("Время через которое бот восстановит своих характеристики после получения повреждений")]
	public float DAMAGE_REDUCTION_TIME_SEC = 30f;

	// Token: 0x04001F73 RID: 8051
	[GAttribute4("Минимальный урон который должен пулучить бот что бы получить точку опастности")]
	public float MIN_DAMAGE_SCARE = 20f;

	// Token: 0x04001F74 RID: 8052
	[GAttribute4("Вероятность того что бот побежит если в него попасть пока он в укрытии и не может/видет стрелять во врага")]
	public float CHANCE_TO_RUN_CAUSE_DAMAGE_0_100 = 35f;

	// Token: 0x04001F75 RID: 8053
	[GAttribute4("Через Х сек враг перестает выдваться раздачиком задач ботам.")]
	public float TIME_TO_FORGOR_ABOUT_ENEMY_SEC = 52f;

	// Token: 0x04001F76 RID: 8054
	[GAttribute4("Через Х сек бот будет искать врага придя на место его последнего видения! должен быть меньше чем TIME_TO_FORGOR_ABOUT_ENEMY_SEC")]
	public float TIME_TO_FIND_ENEMY = 22f;

	// Token: 0x04001F77 RID: 8055
	[GAttribute4("")]
	public float MAX_AGGRO_BOT_DIST = 100f;

	// Token: 0x04001F78 RID: 8056
	[GAttribute4("Коэфицент точности восприятия позиции ткуда по игроку попали больше - точнее;")]
	public float HIT_POINT_DETECTION = 4f;

	// Token: 0x04001F79 RID: 8057
	[GAttribute4("Коэфициент точки опастности при поиске укрытия. Опасная точка")]
	public float DANGER_POINT_CHOOSE_COEF = 1f;

	// Token: 0x04001F7A RID: 8058
	[GAttribute4("Коэфициент точки опастности при поиске укрытия. Простая точка")]
	public float SIMPLE_POINT_CHOOSE_COEF = 0.4f;

	// Token: 0x04001F7B RID: 8059
	[GAttribute4("Какойто коэфициент при поиске точки укрытия")]
	public float LASTSEEN_POINT_CHOOSE_COEF = 0.2f;

	// Token: 0x04001F7C RID: 8060
	[GAttribute4("Какойто коэфициент при поиске точки укрытия")]
	public float COVER_DIST_COEF = 1.5f;

	// Token: 0x04001F7D RID: 8061
	[GAttribute4("")]
	public float DIST_TO_FOUND_SQRT = 400f;

	// Token: 0x04001F7E RID: 8062
	[GAttribute4("Ищет ли игрок противника при наличии GoalTarget")]
	public bool SEARCH_TARGET = true;

	// Token: 0x04001F7F RID: 8063
	[GAttribute4("если флаг установлен хотя бы у одного бота в ботгруппе, то враждебной становится вся группа, в которой есть один враждебный игрок-ЧВК")]
	public bool ENEMY_BY_GROUPS_PMC_PLAYERS = true;

	// Token: 0x04001F80 RID: 8064
	[GAttribute4("если флаг установлен хотя бы у одного бота в ботгруппе, то враждебной становится вся группа, в которой есть один враждебный дикий игрок")]
	public bool ENEMY_BY_GROUPS_SAVAGE_PLAYERS;

	// Token: 0x04001F81 RID: 8065
	[GAttribute4("Если true то боссы не меняют своё поведение для игрока с высокой репутаций скупщика")]
	public bool BOSS_IGNORE_LOYALTY;

	// Token: 0x04001F82 RID: 8066
	[GAttribute4("являются ли бировцы (живые игроки) врагами по умолчанию для этого бота")]
	public EWarnBehaviour DEFAULT_BEAR_BEHAVIOUR = EWarnBehaviour.AlwaysEnemies;

	// Token: 0x04001F83 RID: 8067
	[GAttribute4("являются ли юсеки (живые игроки) врагами по умолчанию для этого бота")]
	public EWarnBehaviour DEFAULT_USEC_BEHAVIOUR = EWarnBehaviour.AlwaysEnemies;

	// Token: 0x04001F84 RID: 8068
	[GAttribute4("являются ли дикие (живые игроки) врагами по умолчанию для этого бота")]
	public EWarnBehaviour DEFAULT_SAVAGE_BEHAVIOUR = EWarnBehaviour.Neutral;

	// Token: 0x04001F85 RID: 8069
	[GAttribute4("список дружественных типов ботов")]
	public WildSpawnType[] FRIENDLY_BOT_TYPES = new WildSpawnType[0];

	// Token: 0x04001F86 RID: 8070
	[GAttribute4("список нейтральных типов ботов. Если бот не может предупреждать, то все боты из этого списка становятся дружественными или враждебными в зависимости от значения DEFAULT_ENEMY_SAVAGE")]
	public WildSpawnType[] WARN_BOT_TYPES = new WildSpawnType[0];

	// Token: 0x04001F87 RID: 8071
	[GAttribute4("список враждебных типов ботов")]
	public WildSpawnType[] ENEMY_BOT_TYPES = new WildSpawnType[0];

	// Token: 0x04001F88 RID: 8072
	[GAttribute4("список ботов, при атаке на которых бот будет считать игрока враждебным")]
	public WildSpawnType[] REVENGE_BOT_TYPES = new WildSpawnType[]
	{
		WildSpawnType.assault,
		WildSpawnType.marksman,
		WildSpawnType.bossBully,
		WildSpawnType.followerBully,
		WildSpawnType.bossKilla,
		WildSpawnType.bossKojaniy,
		WildSpawnType.followerKojaniy,
		WildSpawnType.cursedAssault,
		WildSpawnType.bossGluhar,
		WildSpawnType.followerGluharAssault,
		WildSpawnType.followerGluharSecurity,
		WildSpawnType.followerGluharScout,
		WildSpawnType.followerGluharSnipe,
		WildSpawnType.followerSanitar,
		WildSpawnType.bossSanitar,
		WildSpawnType.assaultGroup,
		WildSpawnType.bossTagilla,
		WildSpawnType.bossTagillaAgro,
		WildSpawnType.bossKillaAgro,
		WildSpawnType.followerTagilla,
		WildSpawnType.bossBoar,
		WildSpawnType.bossKolontay,
		WildSpawnType.followerKolontayAssault,
		WildSpawnType.followerKolontaySecurity,
		WildSpawnType.bossBoarSniper,
		WildSpawnType.followerBoar,
		WildSpawnType.followerBoarClose1,
		WildSpawnType.followerBoarClose2,
		WildSpawnType.gifter
	};

	// Token: 0x04001F89 RID: 8073
	[GAttribute4("Босс может предупреждать игрока на равных со свитой")]
	public bool FOLLOWER_AND_BOSS_WARN_EQUAL_PRIORITY;

	// Token: 0x04001F8A RID: 8074
	[GAttribute4("Игнорирование дружественного огня для ботов-зомби")]
	public bool MUTUAL_IGNORE_FRIENDLY_FIRE;

	// Token: 0x04001F8B RID: 8075
	public float MAX_AGGRO_BOT_DIST_UPPER_LIMIT = 400f;

	// Token: 0x04001F8C RID: 8076
	[GAttribute4("")]
	public float MAX_AGGRO_BOT_DIST_SQR_UPPER_LIMIT = 40000f;

	// Token: 0x04001F8D RID: 8077
	[GAttribute4("")]
	public float MAX_AGGRO_BOT_DIST_SQR;

	// Token: 0x04001F8E RID: 8078
	[GAttribute4("при беге когда до точки укрытия остается меньше Х то базовые опасные точки обнуляются")]
	public float DIST_TO_STOP_RUN_ENEMY = 15f;

	// Token: 0x04001F8F RID: 8079
	[GAttribute4("Угл по которому бот понимает что противник смотриит на него")]
	public float ENEMY_LOOK_AT_ME_ANG = 15f;

	// Token: 0x04001F90 RID: 8080
	[GAttribute4("min  Уровень агрессивности. [0....inf] На этот коеф умножается собственная сила => вероятность тактических моделей.")]
	public float MIN_START_AGGRESION_COEF = 1f;

	// Token: 0x04001F91 RID: 8081
	[GAttribute4("max")]
	public float MAX_START_AGGRESION_COEF = 3f;

	// Token: 0x04001F92 RID: 8082
	[GAttribute4("Расстояние с которого бот может \"ощутить\" пулю")]
	public float BULLET_FEEL_DIST = 160f;

	// Token: 0x04001F93 RID: 8083
	[GAttribute4("Квадрат расстояния если ближе которого пуля ударится рядом с ботов то он ее воспримет (и если бы в укрытии то посчитает укрытии плохим)")]
	public float BULLET_FEEL_CLOSE_SDIST = 1f;

	// Token: 0x04001F94 RID: 8084
	[GAttribute4("Шанс на то что после потери из виду врага и не имея нового бот пойдет искать врага сразу. Применимо только при атакующей тактики. (дальше идет проверка на свою силу и силу врага.)")]
	public float ATTACK_IMMEDIATLY_CHANCE_0_100 = 40f;

	// Token: 0x04001F95 RID: 8085
	[GAttribute4("Шанс показать фак в момент когда бот увидит игрока")]
	public float CHANCE_FUCK_YOU_ON_CONTACT_100 = 10f;

	// Token: 0x04001F96 RID: 8086
	[GAttribute4("Насколько падает агресия бота если убьют когонить в его группе.")]
	public float FRIEND_DEAD_AGR_LOW = -0.2f;

	// Token: 0x04001F97 RID: 8087
	[GAttribute4("Насколько растет агресия если кто то умер недалеко от них")]
	public float FRIEND_AGR_KILL = 0.2f;

	// Token: 0x04001F98 RID: 8088
	[GAttribute4("")]
	public float LAST_ENEMY_LOOK_TO = 40f;

	// Token: 0x04001F99 RID: 8089
	[GAttribute4("")]
	public bool CAN_RECEIVE_PLAYER_REQUESTS_BEAR;

	// Token: 0x04001F9A RID: 8090
	[GAttribute4("")]
	public bool CAN_RECEIVE_PLAYER_REQUESTS_USEC;

	// Token: 0x04001F9B RID: 8091
	[GAttribute4("")]
	public bool CAN_RECEIVE_PLAYER_REQUESTS_SAVAGE;

	// Token: 0x04001F9C RID: 8092
	[GAttribute4("Если бота атакует группа и параметр равен FALSE, то бот в ответ атакует тлько агрессора. Если TRUE - то всю группу агрессора")]
	public bool REVENGE_TO_GROUP;

	// Token: 0x04001F9D RID: 8093
	[GAttribute4("Если флаг установлен, то бот атакует агрессора против игрока-дикого")]
	public bool REVENGE_FOR_SAVAGE_PLAYERS = true;

	// Token: 0x04001F9E RID: 8094
	[GAttribute4("")]
	public bool CAN_USE_MEDS = true;

	// Token: 0x04001F9F RID: 8095
	[GAttribute4("")]
	public float SUSPETION_POINT_CHANCE_ADD100 = 90f;

	// Token: 0x04001FA0 RID: 8096
	[GAttribute4("")]
	public bool AMBUSH_WHEN_UNDER_FIRE = true;

	// Token: 0x04001FA1 RID: 8097
	[GAttribute4("Псоле того как чела напугали выстрелами и загнали в амбуш - он будет иметь к такому резист на Х сек")]
	public float AMBUSH_WHEN_UNDER_FIRE_TIME_RESIST = 60f;

	// Token: 0x04001FA2 RID: 8098
	[GAttribute4("Может ли бот лутать кластер в ботзоне с боссом")]
	public bool CAN_LOOT_BOSS_CLUSTER = true;

	// Token: 0x04001FA3 RID: 8099
	[GAttribute4("Если чел выл виден кем то менее Х сек назад - то мы его идем атаковать")]
	public float ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN = 2.5f;

	// Token: 0x04001FA4 RID: 8100
	[GAttribute4("Если чел выл виден кем то менее Х сек назад - и мы вне укрытия и укрытия нет то мы похлдим и подожем его.")]
	public float HOLD_IF_PROTECT_DELTA_LAST_TIME_SEEN = 8.5f;

	// Token: 0x04001FA5 RID: 8101
	[GAttribute4("Когда бот ищет укрытие (в некоторых случаях) если поселедний видимый враг был виден меньше чем Х времени назад то будет пытаться найти позицию со стрельбой")]
	public float FIND_COVER_TO_GET_POSITION_WITH_SHOOT = 2f;

	// Token: 0x04001FA6 RID: 8102
	[GAttribute4("какой тип времени браться для того что бы решить атаковать или нет. Реальный видимы или \"по ощущениям\"")]
	public bool PROTECT_TIME_REAL = true;

	// Token: 0x04001FA7 RID: 8103
	[GAttribute4("Шанс что бот когда предупреждает игрока он посреляет рядом а не говорит")]
	public float CHANCE_SHOOT_WHEN_WARN_PLAYER_100 = 25f;

	// Token: 0x04001FA8 RID: 8104
	[GAttribute4("")]
	public bool CAN_PANIC_IS_PROTECT;

	// Token: 0x04001FA9 RID: 8105
	[GAttribute4("Не убегать для защиты себя")]
	public bool NO_RUN_AWAY_FOR_SAFE;

	// Token: 0x04001FAA RID: 8106
	[GAttribute4("Если в части тела меньше чем Х то она будет подвержена лечению")]
	public float PART_PERCENT_TO_HEAL = 0.65f;

	// Token: 0x04001FAB RID: 8107
	[GAttribute4("Когда бот защищает когото и последний врга был виден больше чем Х сек назад то можно попытаться похиляться.")]
	public float PROTECT_DELTA_HEAL_SEC = 10f;

	// Token: 0x04001FAC RID: 8108
	[GAttribute4("")]
	public bool CAN_STAND_BY = true;

	// Token: 0x04001FAD RID: 8109
	[GAttribute4("Может ли бот кдать реквесты другим ботам.")]
	public bool CAN_THROW_REQUESTS = true;

	// Token: 0x04001FAE RID: 8110
	[GAttribute4("После того как бот скажет фразу следущий бот из этойже группы сможет сказать фразу только через Х. Если Х<0 то задержки нет.")]
	public float GROUP_ANY_PHRASE_DELAY = -1f;

	// Token: 0x04001FAF RID: 8111
	[GAttribute4("Тоже самое что и GROUP_ANY_PHRASE_DELAY только относится к конкретному типу фразы")]
	public float GROUP_EXACTLY_PHRASE_DELAY = -1f;

	// Token: 0x04001FB0 RID: 8112
	[GAttribute4("Тоже самое что и GROUP_ANY_PHRASE_DELAY только относится к конкретному типу фразы")]
	public float GROUP_EXACTLY_PHRASE_DELAY_MAX = 60f;

	// Token: 0x04001FB1 RID: 8113
	[GAttribute4("При наличие врага что бы бот начал хилится враг должен быть дальше чем Х метров")]
	public float DIST_TO_ENEMY_YO_CAN_HEAL = 30f;

	// Token: 0x04001FB2 RID: 8114
	[GAttribute4("Шанс что после первых 2 действий при предупреждении бот будет стоять и ждать след 4 сек.")]
	public float CHANCE_TO_STAY_WHEN_WARN_PLAYER_100 = 80f;

	// Token: 0x04001FB3 RID: 8115
	[GAttribute4("Выйдет из догфайта")]
	public float DOG_FIGHT_OUT = 5f;

	// Token: 0x04001FB4 RID: 8116
	[GAttribute4("Войдет в догфайт")]
	public float DOG_FIGHT_IN = 3f;

	// Token: 0x04001FB5 RID: 8117
	[GAttribute4("Если бот вошел в догфайт более 2 раз за Х сек он вместо этого будет стрелять с места.")]
	public float SHOOT_INSTEAD_DOG_FIGHT = 6f;

	// Token: 0x04001FB6 RID: 8118
	[GAttribute4("Дистанция для перехода в амбушь для пистолетов и шотганов")]
	public float PISTOL_SHOTGUN_AMBUSH_DIST = 30f;

	// Token: 0x04001FB7 RID: 8119
	[GAttribute4("Дистанция для перехода в амбушь для остального")]
	public float STANDART_AMBUSH_DIST = 100f;

	// Token: 0x04001FB8 RID: 8120
	[GAttribute4("Коэфициент для пересчета силы игрока в амбуш дистанс")]
	public float AI_POWER_COEF = 120f;

	// Token: 0x04001FB9 RID: 8121
	[GAttribute4("")]
	public float COVER_SECONDS_AFTER_LOSE_VISION = 10f;

	// Token: 0x04001FBA RID: 8122
	[GAttribute4("При поиске укрытий бот будет всегда ныкаться если он имеет повреждения")]
	public bool COVER_SELF_ALWAYS_IF_DAMAGED;

	// Token: 0x04001FBB RID: 8123
	[GAttribute4("Если врга был виден менее Х сек назад то дист до укрытия для бега будет больше на 1.5")]
	public float SEC_TO_MORE_DIST_TO_RUN = 10f;

	// Token: 0x04001FBC RID: 8124
	[GAttribute4("Перерыв между лечением.")]
	public float HEAL_DELAY_SEC = 5f;

	// Token: 0x04001FBD RID: 8125
	[GAttribute4("Задержка для ощущения попадания если бот настороже")]
	public float HIT_DELAY_WHEN_HAVE_SMT = -1f;

	// Token: 0x04001FBE RID: 8126
	[GAttribute4("Задержка для ощущения попадания если бот в мирном")]
	public float HIT_DELAY_WHEN_PEACE = -1f;

	// Token: 0x04001FBF RID: 8127
	[GAttribute4("Бот говорит только через очередь фраз и по приоритетам")]
	public bool TALK_WITH_QUERY = true;

	// Token: 0x04001FC0 RID: 8128
	[GAttribute4("Сколько времени бот будет паниковать min")]
	public float DANGER_EXPIRE_TIME_MIN = 0.4f;

	// Token: 0x04001FC1 RID: 8129
	[GAttribute4("Сколько времени бот будет паниковать max")]
	public float DANGER_EXPIRE_TIME_MAX = 1.2f;

	// Token: 0x04001FC2 RID: 8130
	[GAttribute4("Вес шанса бега при сильной паники")]
	public float PANIC_RUN_WEIGHT = 1f;

	// Token: 0x04001FC3 RID: 8131
	[GAttribute4("Вес шанса сесть при сильной паники")]
	public float PANIC_SIT_WEIGHT = 80f;

	// Token: 0x04001FC4 RID: 8132
	[GAttribute4("Вес шанса лечь при сильной паники")]
	public float PANIC_LAY_WEIGHT = 20f;

	// Token: 0x04001FC5 RID: 8133
	[GAttribute4("Вес шанса ничего не делать при легкой панике")]
	public float PANIC_NONE_WEIGHT = 40f;

	// Token: 0x04001FC6 RID: 8134
	[GAttribute4("Шанс сесть если паника была легкой (выстрел не в бота или рядом)")]
	public float PANIC_SIT_WEIGHT_PEACE = 60f;

	// Token: 0x04001FC7 RID: 8135
	[GAttribute4("Может ли бот исполнять реквесты")]
	public bool CAN_EXECUTE_REQUESTS = true;

	// Token: 0x04001FC8 RID: 8136
	[GAttribute4("Может ли бот предупреждать игроков")]
	public bool CAN_WARN_SELF = true;

	// Token: 0x04001FC9 RID: 8137
	[GAttribute4("Если урон был нанесет с дистанции меньше чем Х то бот этого врага \"заметит\", даже если он к нему спиной.")]
	public float DIST_TO_ENEMY_SPOTTED_ON_HIT = 20f;

	// Token: 0x04001FCA RID: 8138
	[GAttribute4("Сколько бот находитьcя в режиме \"под огнем\"")]
	public float UNDER_FIRE_PERIOD = 2.5f;

	// Token: 0x04001FCB RID: 8139
	[GAttribute4("Использовать медецину только из СейфКонтейнера")]
	public bool MEDS_ONLY_SAFE_CONTAINER;

	// Token: 0x04001FCC RID: 8140
	[GAttribute4("Может ли бот выкидывать вещи")]
	public bool CAN_DROP_ITEMS = true;

	// Token: 0x04001FCD RID: 8141
	[GAttribute4("Может ли бот поднимать вещи выброшеные другими игроками")]
	public bool CAN_TAKE_ITEMS;

	// Token: 0x04001FCE RID: 8142
	[GAttribute4("Дистанция с которой бот увидит и запомнит брошенный предмет")]
	public float THROW_DIST_TO_SEE = 30f;

	// Token: 0x04001FCF RID: 8143
	[GAttribute4("")]
	public bool CAN_TAKE_ANY_ITEM;

	// Token: 0x04001FD0 RID: 8144
	[GAttribute4("Будет ли бот преследовать топористов")]
	public bool WILL_PERSUE_AXEMAN;

	// Token: 0x04001FD1 RID: 8145
	[GAttribute4("Максимальная дистанция на которой бот бдует преследовать топориста бегом.")]
	public float MAX_DIST_TO_RUN_PERSUE_AXEMAN = 200f;

	// Token: 0x04001FD2 RID: 8146
	[GAttribute4("Максимальная дистанция на которой бот бдует преследовать топориста")]
	public float MAX_DIST_TO_PERSUE_AXEMAN = 120f;

	// Token: 0x04001FD3 RID: 8147
	[GAttribute4("Использование хирург набора только из сейф контейнера")]
	public bool SURGE_KIT_ONLY_SAFE_CONTAINER = true;

	// Token: 0x04001FD4 RID: 8148
	[GAttribute4("")]
	public bool CAN_USE_LONG_COVER_POINTS = true;

	// Token: 0x04001FD5 RID: 8149
	[GAttribute4("Можно ли есть-пить")]
	public bool CAN_USE_FOOD_DRINK = true;

	// Token: 0x04001FD6 RID: 8150
	[GAttribute4("Минимальная переодичность для есть-пить")]
	public float FOOD_DRINK_DELAY_SEC = 40f;

	// Token: 0x04001FD7 RID: 8151
	[GAttribute4("Что именно делать когда приходишь к трупу  1 - использовать набор медециню 2 - облутать.  Дефолт - смотреть. public bool CAN_TALK = true;")]
	public int HOW_WORK_OVER_DEAD_BODY;

	// Token: 0x04001FD8 RID: 8152
	[GAttribute4("Стартовая пауза при подходе к трупу (в это время говорится фраза)")]
	public float DEADBODYWORK_INITIAL_DELAY = 3f;

	// Token: 0x04001FD9 RID: 8153
	[GAttribute4("Пауза при осмотре предметов на трупе (имитация обыска контейнеров)")]
	public float DEADBODYWORK_CHECK_ITEMS_DELAY = 3f;

	// Token: 0x04001FDA RID: 8154
	[GAttribute4("Пауза после каждого взятия предмета")]
	public float DEADBODYWORK_MOVE_ITEMS_DELAY = 2f;

	// Token: 0x04001FDB RID: 8155
	[GAttribute4("Пауза после каждого выбрасывания предмета")]
	public float DEADBODYWORK_DROP_ITEMS_DELAY = 1f;

	// Token: 0x04001FDC RID: 8156
	[GAttribute4("може ли говорить    ")]
	public bool CAN_TALK = true;

	// Token: 0x04001FDD RID: 8157
	public bool ACTIVE_FORCE_ATTACK_EVENTS = true;

	// Token: 0x04001FDE RID: 8158
	public bool ACTIVE_FOLLOW_PLAYER_EVENTS = true;

	// Token: 0x04001FDF RID: 8159
	[GAttribute4("Бот может быть призван на помощь боссом (Например, Тагиллой или Кабаном")]
	public bool MAY_BE_CALLED_FOR_HELP;

	// Token: 0x04001FE0 RID: 8160
	[GAttribute4("Количество дополнительных подарков, которые может бот в слое GifterLayer")]
	public int GIFTER_ADDITIONAL_GIFTS;

	// Token: 0x04001FE1 RID: 8161
	[GAttribute4("Если направление прицеливания отличается от направления на цель больше чем этот угол, то БТР не будет стрелять")]
	public float ANGLE_TO_SHOOT_BTR = 5f;

	// Token: 0x04001FE2 RID: 8162
	[GAttribute4("Скорость поворота башни БТРа")]
	public float ROTATION_SPEED_BTR = 2f;

	// Token: 0x04001FE3 RID: 8163
	[GAttribute4("Игнорирует попадания по себе от других ботов")]
	public bool IGNORE_ANOTHER_BOTS_BEING_HIT;

	// Token: 0x04001FE4 RID: 8164
	[GAttribute4("Расстояние, на котором боты держатся об БТРа")]
	public float AVOID_BTR_RADIUS_SQR = 1600f;

	// Token: 0x04001FE5 RID: 8165
	[GAttribute4("Невидимые снайперы не атакуют бота с этим флагом")]
	public bool SNIPER_FIRE_IMMUNE;

	// Token: 0x04001FE6 RID: 8166
	[GAttribute4("Если флаг установлен, то во враги добавляются только по причинам из списка VALID_REASONS_TO_ADD_ENEMY")]
	public bool USE_ADD_TO_ENEMY_VALIDATION;

	// Token: 0x04001FE7 RID: 8167
	[GAttribute4("Список валидных причин для добавления враги при условии что флаг USE_ADD_TO_ENEMY_VALIDATION установлен")]
	public EBotEnemyCause[] VALID_REASONS_TO_ADD_ENEMY;

	// Token: 0x04001FE8 RID: 8168
	[GAttribute4("Проверяет наличие метки неизвестных. И не добавляет во враги если она есть")]
	public bool CHECK_MARK_OF_UNKNOWS;

	// Token: 0x04001FE9 RID: 8169
	[GAttribute4("В каком радиусе бот сообщит информацию о враге когда заметит его")]
	public float SDIST_TO_DELIVER_INFO_WHEN_ENEMY = 2500f;

	// Token: 0x04001FEA RID: 8170
	[GAttribute4("Время на которое бот поставит растяжку")]
	public int TRIPWIRE_INERT_TIME = 1200;

	// Token: 0x04001FEB RID: 8171
	[GAttribute4("Если бот пройдет через ловушку она не сработает")]
	public bool IGNORE_TRAP;

	// Token: 0x04001FEC RID: 8172
	[GAttribute4("Шанс что если бот пройдет через растяжку она не сработает")]
	public float CHANCE_TO_IGNORE_TRIPWIRE;

	// Token: 0x04001FED RID: 8173
	[GAttribute4("Шанс на деактивацию растяжки")]
	public float CHACE_TO_DEACTIVATE = 100f;

	// Token: 0x04001FEE RID: 8174
	[GAttribute4("Если плеер становиться Drunk то этот бот будет его слушаться")]
	public bool REACT_ADD_DRUNK_ENEMY;

	// Token: 0x04001FEF RID: 8175
	[GAttribute4("Если враг дальше чем Х то асаутеры и марксмены будут прятаться")]
	public float DIST_TO_HIDE_ASSAULT = 95f;

	// Token: 0x04001FF0 RID: 8176
	[GAttribute4("Как долго боты из волнового спавна будут патрулироват зону при включенном параметре KeepZoneOnSpawn")]
	public float KEEP_ZONE_ON_SPAWN_TIME_SEC = 600f;

	// Token: 0x04001FF1 RID: 8177
	[GAttribute4("Бот игнорирует всякие разные точки опастности (ловушки к примеру)")]
	public bool IGNORE_DANGER_PLACES;

	// Token: 0x04001FF2 RID: 8178
	[GAttribute4("Для слоя PushAndSuppressLayer дистанция с которой бот НЕ будет пушить")]
	public float PUSH_AND_SUPPRESS_HIDE = 70f;

	// Token: 0x04001FF3 RID: 8179
	[GAttribute4("Для слоя PushAndSuppressLayer дистанция с которой бот будет СИЛЬНО пушить")]
	public float PUSH_AND_SUPPRESS_PUSH = 20f;
}
