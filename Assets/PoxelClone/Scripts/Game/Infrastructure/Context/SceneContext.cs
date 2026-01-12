using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.PoxelClone.Scripts.Game.Infrastructure.Context
{
    public class SceneContext:MonoBehaviour
    {

        private static SceneContext instance;


        public static SceneContext Instance => instance;

        private void Awake()
        {
            instance = this;
        }


        public void Initialize(IScenePayLoad paylaod)
        {
            
        }
    }
}
