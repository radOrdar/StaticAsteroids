using _Project._Code.Asteroids.Factory;
using _Project._Code.Asteroids.Systems;
using _Project._Code.Collision.Systems;
using _Project._Code.Common;
using _Project._Code.Common.Systems;
using _Project._Code.Drag.System;
using _Project._Code.Hero;
using _Project._Code.Hero.Factory;
using _Project._Code.Input;
using _Project._Code.Input.Systems;
using _Project._Code.Level.Systems;
using _Project._Code.Movement.Systems;
using _Project._Code.Shooting.Factory;
using _Project._Code.Shooting.Systems;
using _Project._Code.StaticData;
using _Project._Code.View.Systems;
using FFS.Libraries.StaticEcs.Unity;
using UnityEngine;

namespace _Project._Code
{
    public class EcsRunner : MonoBehaviour
    {
        private void Start()
        {
            Application.targetFrameRate = 60;
            
            W.Create();
            
            W.Types().RegisterAll();
            UnityEventTypes.Register<WT>();
            
            InitializeServices();
            
            W.Initialize();
            
            GameSys.Create();

            
            GameSys.Add(new InitPlayerSystem());

            //Spawn
            GameSys.Add(new SpawnAsteroidOnStartSystem());
            GameSys.Add(new SpawnBulletSystem());
            
            GameSys.Add(new BindViewPrefabSystem());
            
            //Input
            GameSys.Add(new InitInputSystem());
            GameSys.Add(new EmitRotateInputSystem());
            GameSys.Add(new EmitMoveForwardInputSystem());
            GameSys.Add(new EmitShootInputSystem());
            
            //Movement
            GameSys.Add(new RotateDeltaMoveSystem());
            GameSys.Add(new SetAccelerateOnInputPlayerSystem());
            GameSys.Add(new AccelerateMoveSystem());
            GameSys.Add(new DirectionalDeltaMoveSystem());

            //Drag
            GameSys.Add(new ApplyDragSystem());

            //Level
            GameSys.Add(new EnsureLevelBoundsSystem());
            
            //UpdateTransform
            GameSys.Add(new UpdateTransformPositionSystem());
            GameSys.Add(new UpdateTransformRotationSystem());
            
            //MarkDestructed systems
            GameSys.Add(new DestructOnCollisionTriggerSystem());
            GameSys.Add(new SelfDestructTimerSystem());
            
            //Process Destructed
            GameSys.Add(new BuddingAsteroidOnDestructedSystem());

            //Destroy
            GameSys.Add(new CleanupDestructedSystem());
            
            GameSys.Initialize();
        }

        private void InitializeServices()
        {
            var staticDataService = new StaticDataService();
            staticDataService.Init();
            W.SetResource(staticDataService);
            
            W.SetResource(new TimeService());
            W.SetResource(new PlayerFactory());
            W.SetResource(new BulletFactory());
            W.SetResource(new AsteroidFactory());
        }

        private void Update()
        {
            // Обновление всех систем — вызывается в каждом кадре
            GameSys.Update();
            // Продвижение трекинга изменений (изменения видны в следующем кадре)
            W.Tick();
        }

        private void OnDestroy()
        {
            
            // Уничтожение систем
            GameSys.Destroy();
            // Уничтожение мира и очистка всех данных
            W.Destroy();
        }
    }
}