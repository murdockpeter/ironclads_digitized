using UnityEngine;

namespace Ironclads
{
    public partial class DawnNavalTable
    {
        public bool ClickPlacement {get;private set;}
        public int PlacementShip {get;private set;}=-1;
        Scenario placementScenario;
        Vector2 placementPress;
        bool placementPressed;

        public void SetClickPlacement(bool enabled)
        {
            ClickPlacement=enabled&&scene.scenario.Pantelleria;
            PlacementShip=-1;placementPressed=false;placementScenario=scene.scenario;
            scene.status=ClickPlacement?"Setup placement: click a ship, then click the water. Right-click cancels the pending move.":"Click placement off.";
        }
        public bool PlacementMapPoint(Vector2 point)
        {
            return !scene.globeMode&&!(scene.observability!=null&&scene.observability.PointerOverUI(point))&&point.x>=0&&point.x<Screen.width&&point.y>=0&&point.y<Screen.height&&
                (!scene.showOverlay||(point.x>330&&point.y>55&&(point.x<352||point.y<Screen.height-100)));
        }
        public int PlacementPick(Vector2 point)
        {
            int best=-1;float bestScore=float.PositiveInfinity;
            for(int i=0;i<scene.scenario.ships.Length;i++)
            {
                if(scene.scenario.pantelleria.sunk[i])continue;
                var ship=scene.scenario.ships[i];var model=PantelleriaScenario.Ships[i].model;
                var direction=Quaternion.Euler(0,ship.heading,0)*Vector3.forward*model.length*.42f;
                Vector3 center=scene.view.WorldToScreenPoint(ship.Position+Vector3.up*4);
                Vector3 a=scene.view.WorldToScreenPoint(ship.Position+Vector3.up*4-direction),b=scene.view.WorldToScreenPoint(ship.Position+Vector3.up*4+direction);
                if(center.z<=0||a.z<=0||b.z<=0)continue;
                Vector2 ab=(Vector2)(b-a);float t=ab.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(point-(Vector2)a,ab)/ab.sqrMagnitude):0;
                float distance=Vector2.Distance(point,(Vector2)a+ab*t);
                var side=scene.view.WorldToScreenPoint(ship.Position+Vector3.up*4+Quaternion.Euler(0,ship.heading,0)*Vector3.right*model.beam*.6f);
                float radius=Mathf.Max(9,Vector2.Distance(center,side));
                var marker=scene.view.WorldToScreenPoint(ship.Position+Vector3.up*22);
                float score=Mathf.Min(distance/radius,Vector2.Distance(point,marker)/12);
                if(score<=1&&score<bestScore){best=i;bestScore=score;}
            }
            return best;
        }
        Ray PlacementRay(Vector2 point)
        {
            var camera=scene.view;
            if(camera.orthographic)return camera.ScreenPointToRay(point);
            // Construct direction in camera space: subtracting near-plane world
            // coordinates loses precision when the fleet is tens of km away.
            var corners=new Vector3[4];
            camera.CalculateFrustumCorners(new Rect(0,0,1,1),1,Camera.MonoOrStereoscopicEye.Mono,corners);
            Vector3 viewport=camera.ScreenToViewportPoint(point);
            Vector3 bottom=Vector3.LerpUnclamped(corners[0],corners[3],viewport.x);
            Vector3 top=Vector3.LerpUnclamped(corners[1],corners[2],viewport.x);
            return new Ray(camera.transform.position,camera.transform.TransformDirection(Vector3.LerpUnclamped(bottom,top,viewport.y)));
        }
        public bool PlacementClick(Vector2 point)
        {
            if(!ClickPlacement||!scene.scenario.Pantelleria||!PlacementMapPoint(point))return false;
            int picked=PlacementPick(point);
            if(picked>=0)
            {
                scene.selected=picked;PlacementShip=Own(picked)?picked:-1;
                scene.status=PlacementShip>=0?scene.scenario.ships[picked].name+": click the water to reposition. Right-click cancels.":"You can reposition only ships you control.";
                return true;
            }
            if(PlacementShip<0)return false;
            if(scene.scenario.pantelleria.sunk[PlacementShip]){PlacementShip=-1;scene.status="That ship is sunk; pending placement cancelled.";return false;}
            var ray=PlacementRay(point);var plane=new Plane(Vector3.up,Vector3.zero);
            if(!plane.Raycast(ray,out float distance))return false;
            if(!Place(PlacementShip,ray.GetPoint(distance))){scene.status="Placement rejected: check ship control and map limits.";return false;}
            scene.status=scene.scenario.ships[PlacementShip].name+": repositioned. Heading, speed and clock retained. Click another ship or use Undo.";
            PlacementShip=-1;scene.UpdateWorld();return true;
        }
        void UpdateClickPlacement()
        {
            if(!ClickPlacement)return;
            if(!scene.scenario.Pantelleria||placementScenario!=scene.scenario){SetClickPlacement(false);return;}
            if(PlacementShip>=0&&PlacementShip!=scene.selected)PlacementShip=-1;
            if(Input.GetMouseButtonDown(1)){PlacementShip=-1;placementPressed=false;scene.status="Pending placement cancelled. Click a ship to reposition.";}
            if(Input.GetMouseButtonDown(0)){placementPress=Input.mousePosition;placementPressed=PlacementMapPoint(placementPress);}
            if(Input.GetMouseButtonUp(0))
            {
                if(placementPressed&&Vector2.Distance(placementPress,Input.mousePosition)<6&&!Input.GetKey(KeyCode.LeftAlt)&&!Input.GetKey(KeyCode.RightAlt))PlacementClick(Input.mousePosition);
                placementPressed=false;
            }
        }
    }
}
