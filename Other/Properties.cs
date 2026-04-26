using Blender.Utility;
using HarmonyLib;
using JetBrains.Annotations;
using MonoMod.Utils;
using Rewired;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace FlowerBoss;

public class LoadPlayers
{

    public static int[] activeprefabs = { 1, 2, 12, 16, 6, 14, 0, 8};

    public static List<Levels> audiolist = new List<Levels>();

    public static class TheEarthisFlat
    {



        public static DevilLevelBomb devilBomb;

        public static DevilLevelSkull devilSkull;

        public static TrainLevelBlindSpecterEyeProjectile trainEye;

        public static TrainLevelGhostCannonGhost trainGhost;

        public static GameObject ridgePlatform;

        public static FlyingMermaidLevelHomingProjectile mermaidEye;

        public static MouseLevelCherryBombProjectile mouseBomb;

        public static MouseLevelGhostMouseBall mouseBall;

        public static SallyStagePlayLevelLightning sallyLightning;

        public static SallyStagePlayLevelMeteor sallyMeteor;

        public static BeeLevelSecurityGuardBomb guardBomb;

        public static BeeLevelQueenFollower beeOrb;

        public static BeeLevelQueenTriangle beeTriangle;

        public static DragonLevelMeteor dragonMeteor;

        public static DragonLevelPeashot dragonPeashot;

        public static ClownLevelDogBalloon clownDog;

        public static ClownLevelHorseshoe clownShoe;

        public static FlyingGenieLevelSphinx djimmiCat;

        public static FlyingBlimpLevelShootProjectile hildaHa;

        public static FlyingBlimpLevelUFO hildaUFO1;

        public static FlyingBlimpLevelUFO hildaUFO2;

        public static FlyingBlimpLevelStars hildaStar;

        public static FrogsLevelTigerBullet frogsTiger;

        public static FrogsLevelBisonBullet frogsBulls;

        public static FrogsLevelSnakeBullet frogsSnakes;

        public static BeeLevelTurbineBullet beeFist;

        public static BeeLevelGrunt beeWorker;

        public static DevilLevelPitchforkBouncingProjectile devilBouncer;

        public static PirateLevelBoatProjectile brineyFire;

        public static PirateLevelShark brineyShark;

        public static ForestPlatformingLevelFlowerGrunt folliesFlower;

        public static BasicProjectile brineyBullet;

        public static DragonLevelCloudPlatform[] dragonCloud;





        public static LevelPlayerController groundplayer;

        public static PlanePlayerController planeplayer;



        //Bosses Start

        public static DevilLevelSittingDevil devilsitting;

        public static DevilLevelGiantHead devilhead;

        public static FlyingMermaidLevelMermaid cala;

        public static PirateLevelPirate briney;

        public static MouseLevelCanMouse werner;

        public static MouseLevelCat wernercat;

        public static SallyStagePlayLevelSally sally;

        public static SallyStagePlayLevelAngel sallyAngel;

        public static BeeLevelQueen bee;

        public static BeeLevelSecurityGuard beeguard;

        public static BeeLevelAirplane beeairplane;

        public static DragonLevelDragon dragon;

        public static DragonLevelLeftSideDragon dragonleft;

        public static ClownLevelClown beppi;

        public static ClownLevelClownHelium beppihelium;

        public static ClownLevelClownHorse beppihorse;

        public static ClownLevelClownSwing beppiswing;

        public static FlyingGenieLevelGenie djimmi;

        public static FlyingBlimpLevelBlimpLady hilda;

        public static FlyingBlimpLevelMoonLady hildaMoon;

        public static FrogsLevelTall frogstall;

        public static FrogsLevelShort frogsshort;

        public static FrogsLevelMorphed frogsmorphed;

        public static VeggiesLevelCarrot carrot;

        public static VeggiesLevelPotato potato;

        public static VeggiesLevelOnion onion;

        public static SlimeLevelSlime goopy;

        public static BaronessLevelCandyCorn candycorn;

        public static BaronessLevelCupcake cupcake;

        public static BaronessLevelGumball gumball;

        public static BaronessLevelJawbreaker jawbreaker;

        public static BaronessLevelWaffle waffle;

        public static FlowerLevelFlower cagney;

        //Bosses end


        public static Level thelevel;





    }


    public class Properties
    {
        public static bool stupidbool = false;
        public static bool prefabsloaded = false;
        public void Init()
        {
            Plugin.Log("Initializing player properties");
            On.Level.Awake += LoadPrefabs;
            On.FlyingBlimpLevelBlimpLady.PathMovement += hildamove;
            Plugin.Log("Player properties initialized");
        }

        
        public static void LoadPrefabs(On.Level.orig_Awake orig, Level self)
        {
            orig(self);
            if (!audiolist.Contains(self.CurrentLevel))
            {
                foreach (GameObject audiomanager in GameObject.FindObjectsOfType<GameObject>())
                {
                    if (audiomanager.name.Contains("Audio") || audiomanager.name.Contains("audio"))
                    {
                        Plugin.Log("Checking AudioManager: " + audiomanager.name);

                        Plugin.Log(" - AudioManger: " + audiomanager.name + " has " + audiomanager.GetComponentsInChildren<AudioSource>().Length + " AudioSources");
                        if (audiomanager.GetComponentsInChildren<AudioSource>().Length > 20)
                        {
                            audiomanager.SetActive(false);
                            audiomanager.SetActive(true);
                            if (audiomanager.scene.name == "DontDestroyOnLoad")
                            {
                                continue;
                            }
                            Plugin.Log("Cloning AudioManager: " + audiomanager.name);
                            GameObject clone = GameObject.Instantiate(audiomanager);

                            clone.name = audiomanager.name;
                            Plugin.Log(clone.name + " cloned successfully!");
                            GameObject.DontDestroyOnLoad(clone);
                            audiolist.Add(self.CurrentLevel);
                            break;
                        }

                    }
                }
            }

        prefabs:
            if (PrefabListIndex < activeprefabs.Length)//16
            {

                Levels currentlevel = Levels.Pirate;
                switch (activeprefabs[PrefabListIndex])
                {
                    case 0: currentlevel = Levels.Devil; break;
                    case 1: currentlevel = Levels.Train; break;
                    case 2: currentlevel = Levels.FlyingMermaid; break;
                    case 3: currentlevel = Levels.Pirate; break;
                    case 4: currentlevel = Levels.Mouse; break;
                    case 5: currentlevel = Levels.SallyStagePlay; break;
                    case 6: currentlevel = Levels.Bee; break;
                    case 7: currentlevel = Levels.Dragon; break;
                    case 8: currentlevel = Levels.Clown; break;
                    case 9: currentlevel = Levels.FlyingGenie; break;
                    case 10: currentlevel = Levels.Baroness; break;
                    case 11: currentlevel = Levels.Flower; break;
                    case 12: currentlevel = Levels.FlyingBlimp; break;
                    case 13: currentlevel = Levels.Slime; break;
                    case 14: currentlevel = Levels.Frogs; break;
                    case 15: currentlevel = Levels.Veggies; break;
                    case 16: currentlevel = Levels.Platforming_Level_3_2; break;
                    default: break;
                }

                if (currentlevel == self.CurrentLevel)
                {
                    switch (activeprefabs[PrefabListIndex])
                    {
                        case 0: DevilAwake((DevilLevel)self); break;
                        case 1: TrainAwake((TrainLevel)self); break;
                        case 2: MermaidAwake((FlyingMermaidLevel)self); break;
                        case 3: BrineyAwake((PirateLevel)self); break;
                        case 4: WernerAwake((MouseLevel)self); break;
                        case 5: SallyAwake((SallyStagePlayLevel)self); break;
                        case 6: BeeAwake((BeeLevel)self); break;
                        case 7: DragonAwake((DragonLevel)self); break;
                        case 8: BeppiAwake((ClownLevel)self); break;
                        case 9: DjimmiAwake((FlyingGenieLevel)self); break;
                        case 10: BaronessAwake((BaronessLevel)self); break;
                        case 11: FlowerAwake((FlowerLevel)self); break;
                        case 12: HildaAwake((FlyingBlimpLevel)self); break;
                        case 13: SlimeAwake((SlimeLevel)self); break;
                        case 14: FrogsAwake((FrogsLevel)self); break;
                        case 15: RootPackAwake((VeggiesLevel)self); break;
                        case 16: RidgeAwake(); break;
                        default: break;
                    }
                    PrefabListIndex++;
                    goto prefabs;
                }

                else
                {
                    Load(self, currentlevel, false);
                }
            }





        }

        // Token: 0x06000006 RID: 6 RVA: 0x00002866 File Offset: 0x00000A66
        public static void Load(Level caller, Levels level, bool actuallevel)
        {
            caller.StartCoroutine(Properties.waitAndLoad_cr(level, actuallevel));
        }

        // Token: 0x06000007 RID: 7 RVA: 0x00002877 File Offset: 0x00000A77
        public static IEnumerator waitAndLoad_cr(Levels level, bool actuallevel)
        {
            while (SceneLoader.currentlyLoading)
            {
                WeaponCrActive = false;
                yield return null;
            }
            SceneLoader.CurrentLevel = level;
            SceneLoader.LoadScene(LevelProperties.GetLevelScene(level), SceneLoader.Transition.Fade, SceneLoader.Transition.Fade);
        }

        // Token: 0x06000008 RID: 8 RVA: 0x00002890 File Offset: 0x00000A90
        public static void DevilAwake(DevilLevel self)
        {
            TheEarthisFlat.devilBomb = self.giantHead.bombPrefab;
            GameObject.DontDestroyOnLoad(self.giantHead.bombPrefab);
            TheEarthisFlat.devilSkull = self.giantHead.skullPrefab;
            GameObject.DontDestroyOnLoad(self.giantHead.skullPrefab);
            TheEarthisFlat.groundplayer = self.LevelResources.levelPlayer;
            GameObject.DontDestroyOnLoad(self.LevelResources.levelPlayer);
        }

        // Token: 0x06000009 RID: 9 RVA: 0x000028F8 File Offset: 0x00000AF8
        public static void TrainAwake(TrainLevel self)
        {
            TheEarthisFlat.trainEye = self.blindSpecter.eyePrefab;
            GameObject.DontDestroyOnLoad(self.blindSpecter.eyePrefab);
            TheEarthisFlat.trainGhost = self.train.ghouls.cannons.ghostPrefab;
            GameObject.DontDestroyOnLoad(self.train.ghouls.cannons.ghostPrefab);

        }

        // Token: 0x0600000A RID: 10 RVA: 0x00002978 File Offset: 0x00000B78
        public static void MermaidAwake(FlyingMermaidLevel self)
        {

            TheEarthisFlat.mermaidEye = self.mermaid.fishHomerBulletPrefab;
            GameObject.DontDestroyOnLoad(self.mermaid.fishHomerBulletPrefab);

            TheEarthisFlat.cala = GameObject.Instantiate(self.mermaid);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.cala);
            TheEarthisFlat.cala.transform.position = new Vector3(-2000, 0);

            TheEarthisFlat.planeplayer = GameObject.Find("PlayerOne").GetComponent<PlanePlayerController>();
            GameObject.DontDestroyOnLoad(TheEarthisFlat.planeplayer);

        }

        // Token: 0x0600000B RID: 11 RVA: 0x000029C0 File Offset: 0x00000BC0
        public static void WernerAwake(MouseLevel self)
        {

            TheEarthisFlat.mouseBomb = self.mouseCan.cherryBombPrefab;
            GameObject.DontDestroyOnLoad(self.mouseCan.cherryBombPrefab);
            TheEarthisFlat.mouseBall = self.cat.twoGhostMice[0].pinkBallPrefab;
            GameObject.DontDestroyOnLoad(self.cat.twoGhostMice[0].pinkBallPrefab);

            //TheEarthisFlat.werner = self.mouseCan;
            //GameObject.DontDestroyOnLoad(self.mouseCan);
            TheEarthisFlat.wernercat = GameObject.Instantiate(self.cat);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.wernercat);

            //TheEarthisFlat.werner.transform.position = new Vector3(-1000, 0);
            TheEarthisFlat.wernercat.transform.position = new Vector3(-1000, 0);

        }

        // Token: 0x0600000C RID: 12 RVA: 0x00002A38 File Offset: 0x00000C38
        public static void SallyAwake(SallyStagePlayLevel self)
        {

            TheEarthisFlat.sallyLightning = self.angel.lightningPrefab;
            GameObject.DontDestroyOnLoad(self.angel.lightningPrefab);
            TheEarthisFlat.sallyMeteor = self.angel.meteorPrefab;
            GameObject.DontDestroyOnLoad(self.angel.meteorPrefab);

            TheEarthisFlat.sally = GameObject.Instantiate(self.sally);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.sally);
            TheEarthisFlat.sallyAngel = GameObject.Instantiate(self.angel);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.sallyAngel);
            TheEarthisFlat.sally.transform.position = new Vector3(-2000, 0);
            TheEarthisFlat.sallyAngel.transform.position = new Vector3(-2000, 0);


        }

        // Token: 0x0600000D RID: 13 RVA: 0x00002AA4 File Offset: 0x00000CA4
        public static void BeeAwake(BeeLevel self)
        {

            TheEarthisFlat.guardBomb = self.guard.bombPrefab;
            GameObject.DontDestroyOnLoad(self.guard.bombPrefab);
            TheEarthisFlat.beeTriangle = self.queen.trianglePrefab;
            GameObject.DontDestroyOnLoad(self.queen.trianglePrefab);
            TheEarthisFlat.beeFist = self.airplane.bullet;
            GameObject.DontDestroyOnLoad(self.airplane.bullet);
            TheEarthisFlat.beeWorker = self.prefabs.grunt;
            GameObject.DontDestroyOnLoad(self.prefabs.grunt);
            TheEarthisFlat.beeOrb = self.queen.followerPrefab;
            GameObject.DontDestroyOnLoad(self.queen.followerPrefab);

            //TheEarthisFlat.beeguard = GameObject.Instantiate(self.guard);
            //GameObject.DontDestroyOnLoad(TheEarthisFlat.beeguard);
            //TheEarthisFlat.bee = GameObject.Instantiate(self.queen);
            //GameObject.DontDestroyOnLoad(TheEarthisFlat.bee);

            //TheEarthisFlat.beeguard.transform.position = new Vector3(-2000, 0);
            //TheEarthisFlat.bee.transform.position = new Vector3(-2000, 0);


        }

        // Token: 0x0600000E RID: 14 RVA: 0x00002B74 File Offset: 0x00000D74
        public static void DragonAwake(DragonLevel self)
        {

            TheEarthisFlat.dragonMeteor = self.dragon.meteorPrefab;
            GameObject.DontDestroyOnLoad(self.dragon.meteorPrefab);
            TheEarthisFlat.dragonPeashot = self.dragon.peashotPrefab;
            GameObject.DontDestroyOnLoad(self.dragon.peashotPrefab);
            List<DragonLevelCloudPlatform> cloudlist = new List<DragonLevelCloudPlatform>();
            foreach (DragonLevelCloudPlatform cloud in self.platforms)
            {
                DragonLevelCloudPlatform realcloud = GameObject.Instantiate(cloud);
                cloudlist.Add(realcloud);
                GameObject.DontDestroyOnLoad(realcloud);
                realcloud.transform.position = new Vector3(-2000, 0);
            }
            TheEarthisFlat.dragonCloud = cloudlist.ToArray();
            TheEarthisFlat.dragon = GameObject.Instantiate(self.dragon);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.dragon);
            TheEarthisFlat.dragonleft = GameObject.Instantiate(self.leftSideDragon);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.dragonleft);

            TheEarthisFlat.dragon.transform.position = new Vector3(-2000, 0);
            TheEarthisFlat.dragonleft.transform.position = new Vector3(-2000, 0);

        }

        // Token: 0x0600000F RID: 15 RVA: 0x00002BE0 File Offset: 0x00000DE0
        public static void BeppiAwake(ClownLevel self)
        {

            TheEarthisFlat.clownDog = self.clownHelium.regularDog;
            GameObject.DontDestroyOnLoad(self.clownHelium.regularDog);
            TheEarthisFlat.clownShoe = self.clownHorse.regularHorseshoe;
            GameObject.DontDestroyOnLoad(self.clownHorse.regularHorseshoe);

            TheEarthisFlat.beppi = GameObject.Instantiate(self.clown);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.beppi);
            TheEarthisFlat.beppi.transform.position = new Vector3(-2000, 2000);

            TheEarthisFlat.beppihorse = GameObject.Instantiate(self.clownHorse);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.beppihorse);
            TheEarthisFlat.beppihorse.transform.position = new Vector3(-2000, 2000);

            TheEarthisFlat.beppihelium = GameObject.Instantiate(self.clownHelium);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.beppihelium);
            TheEarthisFlat.beppihelium.transform.position = new Vector3(-2000, 2000);

            TheEarthisFlat.beppiswing = GameObject.Instantiate(self.clownSwing);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.beppiswing);
            TheEarthisFlat.beppiswing.transform.position = new Vector3(-2000, 2000);


        }

        // Token: 0x06000010 RID: 16 RVA: 0x00002C4C File Offset: 0x00000E4C
        public static void DjimmiAwake(FlyingGenieLevel self)
        {

            TheEarthisFlat.djimmiCat = self.genie.sphinxPrefab;
            GameObject.DontDestroyOnLoad(self.genie.sphinxPrefab);

            TheEarthisFlat.djimmi = GameObject.Instantiate(self.genie);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.djimmi);
            TheEarthisFlat.djimmi.transform.position = new Vector3(-2000, 0);


        }

        // Token: 0x06000011 RID: 17 RVA: 0x00002C94 File Offset: 0x00000E94
        public static void FlowerAwake(FlowerLevel self)
        {
            TheEarthisFlat.cagney = GameObject.Instantiate(self.flower);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.cagney);
            TheEarthisFlat.cagney.transform.AddPosition(0, -2000);
        }

        public static void HildaAwake(FlyingBlimpLevel self)
        {

            TheEarthisFlat.hildaHa = self.blimpLady.shootProjectilePrefab;
            GameObject.DontDestroyOnLoad(self.blimpLady.shootProjectilePrefab);
            TheEarthisFlat.hildaStar = self.moonLady.starPrefabA;
            GameObject.DontDestroyOnLoad(self.moonLady.starPrefabA);
            TheEarthisFlat.hildaUFO1 = self.moonLady.ufoPrefabA;
            GameObject.DontDestroyOnLoad(self.moonLady.ufoPrefabA);
            TheEarthisFlat.hildaUFO2 = self.moonLady.ufoPrefabB;
            GameObject.DontDestroyOnLoad(self.moonLady.ufoPrefabB);

            TheEarthisFlat.hilda = GameObject.Instantiate(self.blimpLady);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.hilda);
            TheEarthisFlat.hilda.transform.position = new Vector3(-2000, 0);
            //TheEarthisFlat.hildaMoon = self.moonLady;
            //GameObject.DontDestroyOnLoad(self.moonLady);
            //TheEarthisFlat.hildaMoon.transform.position = new Vector3(-2000, 0);

        }

        // Token: 0x06000012 RID: 18 RVA: 0x00002D40 File Offset: 0x00000F40
        public static void FrogsAwake(FrogsLevel self)
        {

            TheEarthisFlat.frogsBulls = self.morphed.bisonBullet;
            GameObject.DontDestroyOnLoad(self.morphed.bisonBullet);
            TheEarthisFlat.frogsSnakes = self.morphed.snakeBullet;
            GameObject.DontDestroyOnLoad(self.morphed.snakeBullet);
            TheEarthisFlat.frogsTiger = self.morphed.tigerBullet;
            GameObject.DontDestroyOnLoad(self.morphed.tigerBullet);

            TheEarthisFlat.frogsshort = GameObject.Instantiate(self.small);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.frogsshort);
            TheEarthisFlat.frogstall = GameObject.Instantiate(self.tall);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.frogstall);
            TheEarthisFlat.frogsmorphed = GameObject.Instantiate(self.morphed);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.frogsmorphed);
            TheEarthisFlat.frogsshort.transform.position = new Vector3(-2000, 0);
            TheEarthisFlat.frogstall.transform.position = new Vector3(-2000, 0);
            TheEarthisFlat.frogsmorphed.transform.position = new Vector3(-2000, 0);


        }

        // Token: 0x06000013 RID: 19 RVA: 0x00002DC8 File Offset: 0x00000FC8
        public static void BrineyAwake(PirateLevel self)
        {

            TheEarthisFlat.brineyFire = self.boat.projectilePrefab;
            GameObject.DontDestroyOnLoad(self.boat.projectilePrefab);
            TheEarthisFlat.brineyShark = self.prefabs.shark;
            GameObject.DontDestroyOnLoad(self.prefabs.shark);
            TheEarthisFlat.brineyBullet = self.pirate.gunProjectile;

            TheEarthisFlat.briney = GameObject.Instantiate(self.pirate);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.briney);
            TheEarthisFlat.briney.transform.position = new Vector3(-2000, 0);


        }

        public static void RootPackAwake(VeggiesLevel self)
        {

            GameObject.DontDestroyOnLoad(self.prefabs.onion);
            TheEarthisFlat.onion = self.prefabs.onion;
            //TheEarthisFlat.onion.transform.position = new Vector3(-2000, 0);

            TheEarthisFlat.potato = GameObject.Instantiate(self.prefabs.potato);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.potato);
            TheEarthisFlat.potato.transform.position = new Vector3(-2000, 0);

            TheEarthisFlat.carrot = self.prefabs.carrot;
            GameObject.DontDestroyOnLoad(self.prefabs.carrot);
            //TheEarthisFlat.carrot.transform.position = new Vector3(-2000, 0);


        }

        public static void SlimeAwake(SlimeLevel self)
        {

            TheEarthisFlat.goopy = GameObject.Instantiate(self.smallSlime);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.goopy);
            TheEarthisFlat.goopy.transform.AddPosition(0, -2000);
            TheEarthisFlat.goopy.StopAllCoroutines();
        }

        public static void BaronessAwake(BaronessLevel self)
        {
            TheEarthisFlat.waffle = GameObject.Instantiate(self.castle.wafflePrefab);
            TheEarthisFlat.gumball = GameObject.Instantiate(self.castle.gumballPrefab);
            TheEarthisFlat.cupcake = GameObject.Instantiate(self.castle.cupcakePrefab);
            TheEarthisFlat.jawbreaker = GameObject.Instantiate(self.castle.jawBreakerPrefab);
            TheEarthisFlat.candycorn = GameObject.Instantiate(self.castle.candyCornPrefab);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.candycorn);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.waffle);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.cupcake);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.jawbreaker);
            GameObject.DontDestroyOnLoad(TheEarthisFlat.gumball);

            TheEarthisFlat.waffle.transform.AddPosition(0, -2000);
            TheEarthisFlat.gumball.transform.AddPosition(0, -2000);
            TheEarthisFlat.cupcake.transform.AddPosition(0, -2000);
            TheEarthisFlat.jawbreaker.transform.AddPosition(0, -2000);
            TheEarthisFlat.candycorn.transform.AddPosition(0 - 2000);
        }

        public static void RidgeAwake()
        {
            TheEarthisFlat.ridgePlatform = GameObject.Instantiate(GameObject.Find("mg_single_platform_6"));
            GameObject.DontDestroyOnLoad(TheEarthisFlat.ridgePlatform);
            TheEarthisFlat.ridgePlatform.transform.AddPosition(0, 2000);
        }



















        public static DevilLevelBomb SpawnBomb(Vector2 pos)
        {
            MinMax minMax = new MinMax(0.5f, 1.5f);
            LevelProperties.Devil.BombEye bombEye = new LevelProperties.Devil.BombEye(300f, 200f, 4f, 2f, 2f, minMax);
            DevilLevelBomb inst = TheEarthisFlat.devilBomb.Create(pos, bombEye, false);
            return inst;
        }

        // Token: 0x06000049 RID: 73 RVA: 0x000038F8 File Offset: 0x00001AF8
        public static DevilLevelSkull SpawnSkull(Vector2 pos)
        {
            MinMax minMax = new MinMax(1f, 2f);
            LevelProperties.Devil.SkullEye skullEye = new LevelProperties.Devil.SkullEye(1f, 50f, 100f, 75f, minMax);
            DevilLevelSkull inst = TheEarthisFlat.devilSkull.Create(pos, skullEye);
            return inst;
        }

        // Token: 0x0600004A RID: 74 File Offset: 0x00003940
        public static TrainLevelBlindSpecterEyeProjectile SpawnEye(Vector2 pos)
        {
            Vector2 time = new Vector2(UnityEngine.Random.Range(1f, 3f), UnityEngine.Random.Range(0.7f, 1.1f));
            TrainLevelBlindSpecterEyeProjectile inst = TheEarthisFlat.trainEye.Create(pos, time, -250, false, 35f);
            return inst;
        }

        // Token: 0x0600004B RID: 75 File Offset: 0x00003977
        public static TrainLevelGhostCannonGhost SpawnGhost(Vector2 pos)
        {
            TrainLevelGhostCannonGhost inst = TheEarthisFlat.trainGhost.Create(pos, 2f, 200f, 50f, 1f, 200f);
            return inst;
        }

        // Token: 0x0600004C RID: 76 File Offset: 0x000039A4
        public static FlyingMermaidLevelHomingProjectile SpawnMermaidEye(Vector2 pos)
        {
            AbstractPlayerController player = PlayerManager.GetPlayer(0);
            string[] array = new string[]
            {
            "Ron",
            "Haryy",
            "Luna",
            "Draco",
            "Neville"
            };
            LevelProperties.FlyingMermaid.HomerFish homerFish = new LevelProperties.FlyingMermaid.HomerFish(150f, 1f, 800f, 2.5f, 4f, 2f, array);
            FlyingMermaidLevelHomingProjectile inst = TheEarthisFlat.mermaidEye.Create(pos, 10f, player, homerFish);
            return inst;
        }

        // Token: 0x0600004D RID: 77 File Offset: 0x00003A28
        public static MouseLevelCherryBombProjectile SpawnWernerBomb(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                Bombvelocity = new Vector2(-300f, 1100f);
            }
            else
            {
                Bombvelocity = new Vector2(300f, 1100f);
            }
            MouseLevelCherryBombProjectile inst = TheEarthisFlat.mouseBomb.Create(pos, Bombvelocity, 1400f, 1000f);
            return inst;
        }

        // Token: 0x0600004E RID: 78 File Offset: 0x00003A9A
        public static MouseLevelGhostMouseBall SpawnPinkBall(Vector2 pos)
        {
            MouseLevelGhostMouseBall inst = TheEarthisFlat.mouseBall.Create(pos, 500f, 1000f);
            return inst;
        }

        // Token: 0x0600004F RID: 79 File Offset: 0x00003AB4
        public static SallyStagePlayLevelLightning SpawnLightning(Vector2 pos)
        {
            pos.y = 200f;
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                LightningSpeed = -300f;
            }
            else
            {
                LightningSpeed = 300f;
            }
            SallyStagePlayLevelLightning inst = TheEarthisFlat.sallyLightning.Create(pos, 0f, LightningSpeed, true);
            inst.Start();
            return inst;
            return inst;
            return inst;
        }

        // Token: 0x06000050 RID: 80 File Offset: 0x00003B24
        public static SallyStagePlayLevelMeteor SpawnMeteor(Vector2 pos)
        {
            string text = "hi";
            LevelProperties.SallyStagePlay.Meteor meteor = new LevelProperties.SallyStagePlay.Meteor(150f, 50, 150f, 50f, 1f, 1f, 1f, text);
            SallyStagePlayLevelMeteor inst = TheEarthisFlat.sallyMeteor.Create(pos.x, 50f, meteor);
            return inst;
        }

        // Token: 0x06000051 RID: 81 File Offset: 0x00003B76
        public static BeeLevelSecurityGuardBomb SpawnGuardBomb(Vector2 pos)
        {
            BeeLevelSecurityGuardBomb inst = TheEarthisFlat.guardBomb.Create(pos, -1, 2f, 1f, 750f, 6);
            return inst;
        }

        // Token: 0x06000052 RID: 82 File Offset: 0x00003B98
        public static DragonLevelMeteor SpawnDragonMeteor(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                DragonBallFireSpeed = 300f;
            }
            else
            {
                DragonBallFireSpeed = -300f;
            }
            DragonLevelMeteor.State state = DragonLevelMeteor.State.Down;

            switch (UnityEngine.Random.Range(0, 3))
            {
                case 0: state = DragonLevelMeteor.State.Up; break;
                case 1: state = DragonLevelMeteor.State.Down; break;
                case 2: state = DragonLevelMeteor.State.Both; break;
                case 3: state = DragonLevelMeteor.State.Forward; break;
            }

            DragonLevelMeteor.Properties properties = new DragonLevelMeteor.Properties(1f, DragonBallFireSpeed, state);
            DragonLevelMeteor inst = TheEarthisFlat.dragonMeteor.Create(pos, properties);
            return inst;
        }

        // Token: 0x06000053 RID: 83 File Offset: 0x00003BFC
        public static DragonLevelPeashot SpawnDragonPeashot(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                DragonPeaShotSpeed = -400f;
            }
            else
            {
                DragonPeaShotSpeed = 400f;
            }
            Vector2 vector = new Vector2(1f, 1f);
            DragonLevelPeashot inst = (DragonLevelPeashot)TheEarthisFlat.dragonPeashot.Create(pos, -20f, vector, DragonPeaShotSpeed);
            return inst;
        }

        // Token: 0x06000054 RID: 84 File Offset: 0x00003C68
        public static BeeLevelQueenTriangle SpawnBeeTriangle(Vector2 pos)
        {
            AbstractPlayerController player = PlayerManager.GetPlayer(0);
            BeeLevelQueenTriangle.Properties properties = new BeeLevelQueenTriangle.Properties(player, 2f, 200f, 5f, 50f, 800f, 2f, 50f, 3, false);
            BeeLevelQueenTriangle inst = TheEarthisFlat.beeTriangle.Create(properties);
            return inst;
        }

        // Token: 0x06000055 RID: 85 File Offset: 0x00003CB8
        public static ClownLevelDogBalloon SpawnDog(Vector2 pos)
        {
            AbstractPlayerController player = PlayerManager.GetPlayer(0);
            string[] array = new string[]
            {
            "Hi",
            "Hello"
            };
            LevelProperties.Clown.HeliumClown heliumClown = new LevelProperties.Clown.HeliumClown(false, 1f, 200f, array, array, array, 100f, 50f, true);
            ClownLevelDogBalloon inst = (ClownLevelDogBalloon)TheEarthisFlat.clownDog.Create(pos);
            inst.Init(1f, pos, 300f, player, heliumClown, true);
            return inst;
        }

        // Token: 0x06000056 RID: 86 File Offset: 0x00003D2C
        public static ClownLevelHorseshoe SpawnShoe(Vector2 pos)
        {
            ClownLevelClownHorse.HorseType horseType = ClownLevelClownHorse.HorseType.Wave;
            ClownLevelHorseshoe inst = (ClownLevelHorseshoe)TheEarthisFlat.clownShoe.Create(pos);
            inst.Init(pos, 300f, 300f, PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.x < pos.x, 3f, LevelProperties.Clown.GetMode(Level.Mode.Hard).CurrentState.horse, horseType);
            return inst;
        }

        // Token: 0x06000057 RID: 87 File Offset: 0x00003DF0
        public static FlyingGenieLevelSphinx SpawnSphynx(Vector2 pos)
        {
            AbstractPlayerController player = PlayerManager.GetPlayer(0);
            string[] array = new string[]
            {
            "hiii",
            "hiiiiiiiii"
            };
            MinMax minMax = new MinMax(2f, 3f);
            LevelProperties.FlyingGenie.Sphinx sphinx = new LevelProperties.FlyingGenie.Sphinx(200f, 300f, array, 2f, 1f, 1f, array, array, 2f, 50f, minMax, 1f, true, 0.7f, 1.4f, 250f, 20f, array[0]);
            FlyingGenieLevelSphinx inst = (FlyingGenieLevelSphinx)TheEarthisFlat.djimmiCat.Create(pos);
            inst.Init(pos, sphinx, player, array, 1);
            return inst;
        }

        // Token: 0x06000058 RID: 88 File Offset: 0x00003E9C
        public static FlyingBlimpLevelShootProjectile SpawnHa(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                HaSpeed1 = 800f;
                HaSpeed2 = 1100f;
            }
            else
            {
                HaSpeed1 = -800f;
                HaSpeed2 = -1100f;
            }
            MinMax minMax = new MinMax(2f, 3f);
            LevelProperties.FlyingBlimp.Shoot shoot = new LevelProperties.FlyingBlimp.Shoot(HaSpeed1, HaSpeed2, 1f, minMax);
            FlyingBlimpLevelShootProjectile inst = TheEarthisFlat.hildaHa.Create(pos, 1f, shoot);
            return inst;
        }

        // Token: 0x06000059 RID: 89 File Offset: 0x00003F30
        public static FlyingBlimpLevelStars SpawnStar(Vector2 pos, bool left)
        {
            MinMax minMax = left ? new MinMax(300f, 400f) : new MinMax(-300f, -400f);
            string[] array = new string[]
            {
            "Hi",
            "Hello"
            };
            LevelProperties.FlyingBlimp.Stars stars = new LevelProperties.FlyingBlimp.Stars(minMax, 8f, 8f, 1f, array, array);
            FlyingBlimpLevelStars inst = TheEarthisFlat.hildaStar.Create(pos, stars);
            return inst;
        }

        // Token: 0x0600005A RID: 90 File Offset: 0x00003F8C
        public static FlyingBlimpLevelUFO SpawnUFO1(Vector2 pos, bool left)
        {
            if (left)
            {
                UFOSpeed = 200f;
            }
            else
            {
                UFOSpeed = -200f;
            }
            FlyingBlimpLevelUFO inst = TheEarthisFlat.hildaUFO1.InstantiatePrefab<FlyingBlimpLevelUFO>();
            //Vector2 vector = new Vector2(pos.x - 50f, pos.y + 20f);
            //Vector2 vector2 = new Vector2(pos.x - 50f, pos.y + 20f);
            string[] array = new string[]
            {
            "Hi",
            "Hello"
            };
            LevelProperties.FlyingBlimp.UFO ufo = LevelProperties.FlyingBlimp.GetMode(Level.Mode.Hard).CurrentState.uFO;
            inst.Init(pos, pos, pos, UFOSpeed, 100f, ufo);
            return inst;
        }

        // Token: 0x0600005B RID: 91 File Offset: 0x0000408C
        public static FlyingBlimpLevelUFO SpawnUFO2(Vector2 pos, bool left)
        {
            if (left)
            {
                UFOSpeed = 200f;
            }
            else
            {
                UFOSpeed = -200f;
            }
            FlyingBlimpLevelUFO inst = TheEarthisFlat.hildaUFO2.InstantiatePrefab<FlyingBlimpLevelUFO>();
            Vector2 vector = new Vector2(pos.x - 50f, pos.y + 20f);
            Vector2 vector2 = new Vector2(pos.x - 50f, pos.y + 20f);
            string[] array = new string[]
            {
            "Hi",
            "Hello"
            };
            LevelProperties.FlyingBlimp.UFO ufo = LevelProperties.FlyingBlimp.GetMode(Level.Mode.Hard).CurrentState.uFO;
            inst.Init(pos, vector, vector2, UFOSpeed, 100f, ufo);
            return inst;
        }

        // Token: 0x0600005C RID: 92 File Offset: 0x0000418C
        public static FrogsLevelTigerBullet SpawnTiger(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                AnimalSpeed = 300f;
            }
            else
            {
                AnimalSpeed = -300f;
            }
            FrogsLevelTigerBullet inst = (FrogsLevelTigerBullet)TheEarthisFlat.frogsTiger.Create(pos, 0);
            return inst;
        }

        // Token: 0x0600005D RID: 93 File Offset: 0x000041E0
        public static FrogsLevelBisonBullet SpawnBull(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                AnimalSpeed = 500f;
            }
            else
            {
                AnimalSpeed = -500f;
            }
            FrogsLevelBisonBullet inst = (FrogsLevelBisonBullet)TheEarthisFlat.frogsBulls.Create(pos, AnimalSpeed);
            return inst;
        }

        // Token: 0x0600005E RID: 94 File Offset: 0x00004234
        public static FrogsLevelSnakeBullet SpawnSnake(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                AnimalSpeed = 400f;
            }
            else
            {
                AnimalSpeed = -400f;
            }
            FrogsLevelSnakeBullet inst = (FrogsLevelSnakeBullet)TheEarthisFlat.frogsSnakes.Create(pos, AnimalSpeed);
            return inst;
        }

        // Token: 0x0600005F RID: 95 File Offset: 0x00004288
        public static BeeLevelQueenFollower SpawnOrb(Vector2 pos)
        {
            AbstractPlayerController player = PlayerManager.GetPlayer(0);
            BeeLevelQueenFollower.Properties properties = new BeeLevelQueenFollower.Properties(player, 1f, 200f, 100f, 3f, 50f, 1f, 1f, true);
            BeeLevelQueenFollower inst = TheEarthisFlat.beeOrb.Create(pos, properties);
            return inst;
        }

        // Token: 0x06000060 RID: 96 File Offset: 0x000042D8
        public static BeeLevelTurbineBullet SpawnFist(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                FistSpeed = 700f;
            }
            else
            {
                FistSpeed = -700f;
            }
            string[] array = new string[]
            {
            "Hi",
            "Hello"
            };
            MinMax minMax = new MinMax(2f, 3f);
            LevelProperties.Bee.TurbineBlasters turbineBlasters = new LevelProperties.Bee.TurbineBlasters(FistSpeed, 5f, array, 3f, minMax);
            BeeLevelTurbineBullet inst = TheEarthisFlat.beeFist.Create(pos, 179f, false, turbineBlasters);
            return inst;
        }

        // Token: 0x06000061 RID: 97 File Offset: 0x00004370
        public static BeeLevelGrunt SpawnWorker(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                FistSpeed = 400f;
            }
            else
            {
                FistSpeed = -400f;
            }
            BeeLevelGrunt inst = TheEarthisFlat.beeWorker.Create(pos, 1, 1, FistSpeed);
            return inst;
        }

        // Token: 0x06000062 RID: 98 File Offset: 0x000043C8
        public static PirateLevelBoatProjectile SpawnBrineyFire(Vector2 pos)
        {
            float x = PlayerManager.TopPlayerPosition.x;
            bool flag = x < pos.x;
            if (flag)
            {
                FistSpeed = 300f;
            }
            else
            {
                FistSpeed = -300f;
            }
            PirateLevelBoatProjectile inst = TheEarthisFlat.brineyFire.Create(pos, FistSpeed, 400f);
            return inst;
        }

        // Token: 0x06000063 RID: 99 File Offset: 0x00004424
        public static PirateLevelShark SpawnShark(Vector2 pos)
        {
            PirateLevelShark inst = TheEarthisFlat.brineyShark.InstantiatePrefab<PirateLevelShark>();
            LevelProperties.Pirate.Shark shark = new LevelProperties.Pirate.Shark(1f, 3f, 1f, 200f, 250f, 1f, pos.x);
            inst.LevelInitWithGroup(shark);
            return inst;
        }

        public static BasicProjectile SpawnBrineyBullet(Vector2 pos)
        {
            BasicProjectile inst = TheEarthisFlat.brineyBullet.Create(pos, MathUtils.DirectionToAngle(new Vector3(PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.x, PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.y + 80) - (Vector3)pos), new Vector3(-1f, -1f, 1f), 800);
            inst.SetParryable(true);
            inst.transform.SetScale(2, 2);
            return inst;
        }

        public static DragonLevelCloudPlatform SpawnCloud(Vector2 pos)
        {
            int index = UnityEngine.Random.Range(0, TheEarthisFlat.dragonCloud.Length - 1);
            Plugin.Log(index.ToString());
            DragonLevelCloudPlatform inst = TheEarthisFlat.dragonCloud[index].InstantiatePrefab<DragonLevelCloudPlatform>();
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartCoroutine(cloudmove_cr(inst));
            return inst;
        }

        private static IEnumerator cloudmove_cr(DragonLevelCloudPlatform cloud)
        {
            while (true)
            {
                cloud.transform.AddPosition(-dragonspeed * 60 * CupheadTime.Delta, 0);
                yield return null;
                if (Mathf.Abs(cloud.transform.position.x) > 2000)
                {
                    UnityEngine.Object.Destroy(cloud.gameObject);
                }
            }
        }


















        //BOSSES START


        public static VeggiesLevelOnion SpawnOnion(Vector2 pos)
        {
            VeggiesLevelOnion inst = TheEarthisFlat.onion.InstantiatePrefab<VeggiesLevelOnion>();
            inst.transform.SetPosition(pos.x, pos.y);
            inst.LevelInitWithGroup(LevelProperties.Veggies.GetMode(Level.Mode.Normal).CurrentState.onion);
            return inst;
        }

        public static VeggiesLevelCarrot SpawnCarrot(Vector2 pos)
        {
            VeggiesLevelCarrot inst = TheEarthisFlat.carrot.InstantiatePrefab<VeggiesLevelCarrot>();
            LevelProperties.Veggies.Carrot Default = LevelProperties.Veggies.GetMode(Level.Mode.Normal).CurrentState.carrot;
            inst.transform.SetPosition(pos.x, pos.y);
            inst.LevelInitWithGroup(Default);
            inst.Start();
            return inst;
        }


        public static DevilLevelSittingDevil SpawnDevilsitting(Vector2 pos)
        {
            DevilLevelSittingDevil inst = TheEarthisFlat.devilsitting.InstantiatePrefab<DevilLevelSittingDevil>();
            inst.LevelInit(LevelProperties.Devil.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.arms[0].transform.SetPosition(-2000, 2000);
            inst.arms[1].transform.SetPosition(-2000, 2000);
            inst.dragonHead.transform.SetPosition(-2000, 2000);
            GameObject.Destroy(inst.arms[0]);
            GameObject.Destroy(inst.arms[1]);
            GameObject.Destroy(inst.dragonHead);

            inst.StartCoroutine(inst.intro_cr());
            //inst.StartPitchfork();
            return inst;
        }

        public static DevilLevelGiantHead SpawnDevilhead(Vector2 pos)
        {
            DevilLevelGiantHead inst = TheEarthisFlat.devilhead.InstantiatePrefab<DevilLevelGiantHead>();
            inst.LevelInit(LevelProperties.Devil.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartBombEye();
            return inst;
        }

        public static FlyingMermaidLevelMermaid SpawnCala(Vector2 pos)
        {
            FlyingMermaidLevelMermaid inst = TheEarthisFlat.cala.InstantiatePrefab<FlyingMermaidLevelMermaid>();
            inst.transform.SetPosition(pos.x, pos.y);
            inst.LevelInit(LevelProperties.FlyingMermaid.GetMode(Level.Mode.Normal));
            inst.IntroContinue();
            return inst;
        }

        public static PirateLevelPirate SpawnBriney(Vector2 pos)
        {
            PirateLevelPirate inst = TheEarthisFlat.briney.InstantiatePrefab<PirateLevelPirate>();
            inst.LevelInit(LevelProperties.Pirate.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            return inst;
        }


        public static MouseLevelCat SpawnWernerCat(Vector2 pos)
        {
            MouseLevelCat inst = TheEarthisFlat.wernercat.InstantiatePrefab<MouseLevelCat>();
            inst.LevelInit(LevelProperties.Mouse.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.properties.CurrentHealth = 10;
            return inst;
        }

        public static SallyStagePlayLevelSally SpawnSally(Vector2 pos)
        {
            SallyStagePlayLevelSally inst = TheEarthisFlat.sally.InstantiatePrefab<SallyStagePlayLevelSally>();
            inst.LevelInit(LevelProperties.SallyStagePlay.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, (float)Level.Current.Ground + 300);

            //inst.StartCoroutine(BringToGround(inst));
            return inst;
        }

        public static SallyStagePlayLevelAngel SpawnSallyAngel(Vector2 pos)
        {
            SallyStagePlayLevelAngel inst = TheEarthisFlat.sallyAngel.InstantiatePrefab<SallyStagePlayLevelAngel>();
            inst.LevelInit(LevelProperties.SallyStagePlay.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.properties.CurrentHealth = 2;
            return inst;
        }

        public static BeeLevelQueen SpawnBee(Vector2 pos)
        {
            BeeLevelQueen inst = TheEarthisFlat.bee.InstantiatePrefab<BeeLevelQueen>();
            inst.LevelInit(LevelProperties.Bee.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.OnIntro();
            return inst;
        }

        public static BeeLevelSecurityGuard SpawnBeeguard(Vector2 pos)
        {
            BeeLevelSecurityGuard inst = TheEarthisFlat.beeguard.InstantiatePrefab<BeeLevelSecurityGuard>();
            inst.LevelInit(LevelProperties.Bee.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartSecurityGuard();
            return inst;
        }

        public static BeeLevelAirplane SpawnBeeAirplane(Vector2 pos)
        {
            BeeLevelAirplane inst = TheEarthisFlat.beeairplane.InstantiatePrefab<BeeLevelAirplane>();
            inst.LevelInit(LevelProperties.Bee.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartIntro();
            return inst;
        }

        public static DragonLevelDragon SpawnDragon(Vector2 pos)
        {
            DragonLevelDragon inst = TheEarthisFlat.dragon.InstantiatePrefab<DragonLevelDragon>();
            inst.LevelInit(LevelProperties.Dragon.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartPeashot();
            return inst;
        }

        public static DragonLevelLeftSideDragon SpawnDragonLeft(Vector2 pos)
        {
            DragonLevelLeftSideDragon inst = TheEarthisFlat.dragonleft.InstantiatePrefab<DragonLevelLeftSideDragon>();
            inst.LevelInit(LevelProperties.Dragon.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartIntro();
            return inst;
        }

        public static ClownLevelClown SpawnBeppi(Vector2 pos)
        {
            ClownLevelClown inst = TheEarthisFlat.beppi.InstantiatePrefab<ClownLevelClown>();
            inst.LevelInit(LevelProperties.Clown.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.Start();
            return inst;
        }

        public static ClownLevelClownHelium SpawnBeppiHelium(Vector2 pos)
        {
            ClownLevelClownHelium inst = TheEarthisFlat.beppihelium.InstantiatePrefab<ClownLevelClownHelium>();
            inst.LevelInit(LevelProperties.Clown.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartHeliumTank();
            return inst;
        }

        public static ClownLevelClownHorse SpawnBeppiHorse(Vector2 pos)
        {
            ClownLevelClownHorse inst = TheEarthisFlat.beppihorse.InstantiatePrefab<ClownLevelClownHorse>();
            inst.LevelInit(LevelProperties.Clown.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartCarouselHorse();
            return inst;
        }

        public static ClownLevelClownSwing SpawnBeppiSwing(Vector2 pos)
        {
            ClownLevelClownSwing inst = TheEarthisFlat.beppiswing.InstantiatePrefab<ClownLevelClownSwing>();
            inst.LevelInit(LevelProperties.Clown.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.StartSwing();
            return inst;
        }

        public static FlyingGenieLevelGenie SpawnDjimmi(Vector2 pos)
        {
            FlyingGenieLevelGenie inst = TheEarthisFlat.djimmi.InstantiatePrefab<FlyingGenieLevelGenie>();
            inst.LevelInit(LevelProperties.FlyingGenie.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.Start();
            return inst;
        }

        public static FlyingBlimpLevelBlimpLady SpawnHilda(Vector2 pos)
        {
            FlyingBlimpLevelBlimpLady inst = TheEarthisFlat.hilda.InstantiatePrefab<FlyingBlimpLevelBlimpLady>();

            inst.transform.SetPosition(pos.x, pos.y);
            inst.LevelInit(LevelProperties.FlyingBlimp.GetMode(Level.Mode.Normal));
            inst.StartCoroutine(hildaPattern(inst));
            return inst;
        }

        public static FlyingBlimpLevelMoonLady SpawnHildaMoon(Vector2 pos)
        {
            FlyingBlimpLevelMoonLady inst = TheEarthisFlat.hildaMoon.InstantiatePrefab<FlyingBlimpLevelMoonLady>();
            inst.LevelInit(LevelProperties.FlyingBlimp.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            return inst;
        }

        public static FrogsLevelTall SpawnFrogTall(Vector2 pos)
        {
            FrogsLevelTall inst = TheEarthisFlat.frogstall.InstantiatePrefab<FrogsLevelTall>();
            inst.transform.SetPosition(pos.x, pos.y);
            inst.LevelInit(LevelProperties.Frogs.GetMode(Level.Mode.Normal));
            try
            {
                inst.state = FrogsLevelTall.State.Idle;
                inst.OnLevelIntro();
                //inst.StartCoroutine(BringToGround(inst));
            }
            catch (Exception e)
            {
                Plugin.Log("ERROR ERROR ERROR ERROR ERROR ERROR REEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEeeeeeeeeeeeeeeeeeeeeeeeeeeeEEEEEEEEEEEEEferageartgeargeaurgheuiorghearuiogrygeayruigaehyguh" + e);
            }
            return inst;
        }

        public static FrogsLevelShort SpawnFrogShort(Vector2 pos)
        {
            FrogsLevelShort inst = TheEarthisFlat.frogsshort.InstantiatePrefab<FrogsLevelShort>();
            inst.LevelInit(LevelProperties.Frogs.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.state = FrogsLevelShort.State.Idle;
            //inst.StartCoroutine(BringToGround(inst));
            inst.OnLevelIntro();
            return inst;
        }

        //public IEnumerator BringToGround(object Self)
        //{
        //    SpriteRenderer self = (SpriteRenderer)Self;
        //    int f = 0;
        //    while (!Physics2D.Raycast(self.transform.position, Vector2.down, 0))
        //    {
        //        self.transform.AddPosition(0, -5);
        //        f++;
        //        if (f > 100)
        //        {
        //            yield return null;
        //        }
        //    }
        //}

        public static FrogsLevelMorphed SpawnFrogMorphed(Vector2 pos)
        {
            FrogsLevelMorphed inst = TheEarthisFlat.frogsmorphed.InstantiatePrefab<FrogsLevelMorphed>();
            inst.LevelInit(LevelProperties.Frogs.GetMode(Level.Mode.Normal));
            inst.transform.SetPosition(pos.x, pos.y);
            inst.Start();
            //inst.StartCoroutine(BringToGround(inst));
            return inst;
        }

        public static VeggiesLevelPotato SpawnPotato(Vector2 pos)
        {
            VeggiesLevelPotato inst = TheEarthisFlat.potato.InstantiatePrefab<VeggiesLevelPotato>();
            inst.LevelInitWithGroup(LevelProperties.Veggies.GetMode(Level.Mode.Normal).CurrentState.potato);
            inst.transform.SetPosition(pos.x, pos.y);
            inst.Start();
            return inst;
        }

        public static BaronessLevelGumball SpawnGumball(Vector2 pos)
        {
            BaronessLevelGumball inst = TheEarthisFlat.gumball.InstantiatePrefab<BaronessLevelGumball>();
            inst.Init(LevelProperties.Baroness.GetMode(Level.Mode.Normal).CurrentState.gumball, pos, 30);
            return inst;
        }

        public static BaronessLevelCupcake SpawnCupCake(Vector2 pos)
        {
            BaronessLevelCupcake inst = TheEarthisFlat.cupcake.InstantiatePrefab<BaronessLevelCupcake>();
            inst.Init(LevelProperties.Baroness.GetMode(Level.Mode.Normal).CurrentState.cupcake, pos, 30);
            return inst;
        }

        public static BaronessLevelCandyCorn SpawnCandyCorn(Vector2 pos)
        {
            BaronessLevelCandyCorn inst = TheEarthisFlat.gumball.InstantiatePrefab<BaronessLevelCandyCorn>();
            inst.Init(LevelProperties.Baroness.GetMode(Level.Mode.Normal).CurrentState.candyCorn, pos, 300, 30);
            return inst;
        }

        public static BaronessLevelWaffle SpawnWaffle(Vector2 pos)
        {
            BaronessLevelWaffle inst = TheEarthisFlat.gumball.InstantiatePrefab<BaronessLevelWaffle>();
            Transform transform = PlayerManager.GetPlayer(PlayerId.PlayerOne).transform;
            inst.Init(LevelProperties.Baroness.GetMode(Level.Mode.Normal).CurrentState.waffle, pos, transform, 300, 30);
            return inst;
        }

        public static BaronessLevelJawbreaker SpawnJawbreaker(Vector2 pos)
        {
            BaronessLevelJawbreaker inst = TheEarthisFlat.jawbreaker.InstantiatePrefab<BaronessLevelJawbreaker>();
            inst.Init(LevelProperties.Baroness.GetMode(Level.Mode.Normal).CurrentState.jawbreaker, PlayerManager.GetPlayer(PlayerId.PlayerOne), pos, 50, 30);
            return inst;
        }

        public static SlimeLevelSlime SpawnSlime(Vector2 pos)
        {
            SlimeLevelSlime inst = TheEarthisFlat.goopy.InstantiatePrefab<SlimeLevelSlime>();
            inst.transform.SetPosition(pos.x, pos.y);
            inst.LevelInit(LevelProperties.Slime.GetMode(Level.Mode.Normal));

            inst.StartCoroutine(GoopyJump(inst));
            return inst;
        }

        public static FlowerLevelFlower SpawnFlower(Vector2 pos)
        {
            
            FlowerLevelFlower inst = TheEarthisFlat.cagney.InstantiatePrefab<FlowerLevelFlower>();
            inst.transform.position = pos;
            inst.LevelInit(LevelProperties.Flower.GetMode(Level.Mode.Normal));
            return inst;
        }

        public static IEnumerator GoopyJump(SlimeLevelSlime self)
        {
            yield return CupheadTime.WaitForSeconds(self, 4.1f);
            self.IntroContinue();
        }
        


        public static void hildamove(On.FlyingBlimpLevelBlimpLady.orig_PathMovement orig, FlyingBlimpLevelBlimpLady self)
        {
            self.angle += self.movementSpeed * CupheadTime.FixedDelta;
            if (self.angle > 6.28318548f)
            {
                self.invert = !self.invert;
                self.angle -= 6.28318548f;
            }
            if (self.angle < 0f)
            {
                self.angle += 6.28318548f;
            }
            float num;
            if (self.invert)
            {
                self.transform.position = self.pivotPoint.position + self.pivotOffset;
                num = -1f;
            }
            else
            {
                self.transform.position = self.pivotPoint.position;
                num = 1f;
            }
            Vector3 b = new Vector3(-Mathf.Sin(self.angle) * self.loopSize, Mathf.Cos(self.angle) * num * self.loopSize, 0f);
            self.transform.AddPosition(b.x, b.y);
        }

        public static IEnumerator hildaPattern(FlyingBlimpLevelBlimpLady self)
        {
            while (true)
            {
                if (self.state == FlyingBlimpLevelBlimpLady.State.Idle)
                {
                    switch (UnityEngine.Random.Range(0, 1))
                    {
                        case 0:
                            self.StartShoot();
                            break;
                        default:
                            self.StartTornado();
                            break;
                    }
                }
                yield return null;
            }
        }


        // Token: 0x0400002C RID: 44
        public static Vector2 Bombvelocity;

        // Token: 0x0400002D RID: 45
        public static float LightningSpeed;

        // Token: 0x0400002E RID: 46
        public static float DragonBallFireSpeed;

        // Token: 0x0400002F RID: 47
        public static float DragonPeaShotSpeed;

        // Token: 0x04000030 RID: 48
        public static float HaSpeed1;

        // Token: 0x04000031 RID: 49
        public static float HaSpeed2;

        // Token: 0x04000032 RID: 50
        public static float UFOSpeed;

        // Token: 0x04000033 RID: 51
        public static float AnimalSpeed;

        // Token: 0x04000034 RID: 52
        static public float FistSpeed;

        static public bool WeaponCrActive = false;

        static public int KahlIndex = 0;

        static public float dragonspeed = 15;

        static int PrefabListIndex = 0;
    }


}
