using UnityEngine;

namespace Ironclads
{
    public partial class UmpirePanel
    {
        void HiddenViewLabels()
        {
            if(!scene.WorldLabelsVisible||scene.globeMode)return;
            if(scene.scenario.Pantelleria){PantShipLabels();return;}
            for(int i=0;i<scene.scenario.ships.Length;i++)
            {
                if(scene.scenario.CloseAction&&scene.scenario.closeAction.logs[i].removed)continue;
                var ship=scene.scenario.ships[i];
                var p=scene.view.WorldToScreenPoint(ship.Position+Vector3.up*(scene.scenario.DoB?36:scene.scenario.James?12:20));
                if(p.z>0&&p.x>10&&p.x<Screen.width-100&&p.y>20&&p.y<Screen.height-25)
                    GUI.Label(new Rect(p.x+8,Screen.height-p.y,180,24),ship.name,small);
            }
        }
    }
}
