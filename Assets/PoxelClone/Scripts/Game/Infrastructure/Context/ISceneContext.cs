using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.PoxelClone.Scripts.Game.Infrastructure.Context
{
    public interface ISceneContext
    {
        void Initialized(IScenePayLoad payLoad);
    }
}
