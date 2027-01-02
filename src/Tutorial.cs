using UnityEngine;
using KSP.Localization;

public sealed partial class RVJet
{
    // This guide deliberately uses only mouse controls. Pilots keep keyboard
    // control when reading it in flight. Only the pointed window owns clicks.
    bool tutorialVisible, guideChinese, guideLanguageChosen;
    int guideIndex;
    Rect guideRect;
    Vector2 guideScroll;
    string guideLock;
    GUIStyle guideBody, guideTitle;

    public void OpenTutorial()
    {
        if (!OwnsActiveCommand()) return;
        if (!guideLanguageChosen)
        {
            guideChinese = (Localizer.CurrentLanguage ?? "").StartsWith("zh",
                System.StringComparison.OrdinalIgnoreCase);
            guideLanguageChosen = true;
        }
        if (guideRect.width < 1) guideRect = new Rect(Screen.width - 582, 56, 560, 450);
        FitGuide();
        CancelPointer();
        tutorialVisible = true;
    }

    void FitGuide()
    {
        guideRect.width = Mathf.Clamp(Screen.width - 12, 1, 560);
        guideRect.height = Mathf.Clamp(Screen.height - 12, 1, 450);
        guideRect.x = Mathf.Clamp(guideRect.x, 0, Screen.width - guideRect.width);
        guideRect.y = Mathf.Clamp(guideRect.y, 0, Screen.height - guideRect.height);
    }

    bool TutorialUnderPointer => tutorialVisible && guideRect.Contains(
        new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y));

    void LockGuideMouse(bool capture)
    {
        if (capture && guideLock == null)
        {
            guideLock = "ReVehicles.Guide." + GetInstanceID();
            InputLockManager.SetControlLock(ControlTypes.CAMERACONTROLS | ControlTypes.ACTIONS_ALL, guideLock);
        }
        else if (!capture && guideLock != null)
        {
            InputLockManager.RemoveControlLock(guideLock);
            guideLock = null;
        }
    }

    void CloseTutorial()
    {
        tutorialVisible = false;
        LockGuideMouse(false);
    }

    static readonly string[,] ConcordePages={
        {"从冷机到起飞","1  启动。停稳，关外舱门，收好滑梯。新手可直接点下方“一键冷启动”，它会设刹车并收油门。也可按空格激活发动机所在级，保留原刹车和油门。\n\n2  准备。轻按并松开 X 收油门。启动约 5 秒后，确认四台 N1 都达到约 21.5%。点“机鼻 5° + 预位四台加力”。等机鼻降到 5°，检查 RH 4/4。重载时尤其需要加力。协和式没有襟翼。\n\n3  滑行。点“松刹车并设 15% 滑行油门”，等几秒。也可点击原版刹车图标松刹车，按住左 Shift 加油门。默认 A/D 转向，短按微调。关闭 SAS，在 3 米/秒以内用 15% 油门持续打满方向，半秒后手轮逐渐介入。角度负左正右，松开回正。X 收油门，按住 B 刹车。\n\n4  起飞。对正跑道，松刹车，按 Z 全油门。看 EAS 左侧的当前空速和右侧的抬头参考值。出现抬头提示时按住 S，机头仰角接近 10° 时松开。稳定爬升后按 G 收轮。驾驶舱内可以逐台取消加力预位。\n\n没有转速？检查分级、控制权和燃料。该级已触发时，排除故障后点“一键冷启动”。滑行按钮灰色时，检查地速不超过 3 米/秒、四个燃油阀 OPEN、转速回到慢车。退出步行和自动驾驶并松开油门键。\n\n停稳下机。关发动机，按 X，等 N1 归零。在飞行面板选“步行至左前门 1L”，设置停车刹车后从里面打开 1L。等客梯就位，朝外按 W 走到底，可选择在机乘员出舱。按 S 退回。洗手间在中部出口后方，点门扇或门边把手开关。\n\n按 C 进出驾驶舱。点“看油门”定位四根油门杆。可拖动教程标题栏。键位均为游戏默认值。","First departure","1  Start. Park with exits closed and slides stowed. Select One-click cold start below for brakes on and idle. Alternatively, use Space on the engine stage. Staging keeps the existing brakes and throttle.\n\n2  Prepare. Tap and release X to idle. After about five seconds, check all four N1 readings for approximately 21.5%. Select 5° nose + arm four reheats. Wait for 5° and check RH 4/4. Use reheat for heavy departures. Concorde has no flaps.\n\n3  Taxi. Click Release brakes + 15% power and allow a few seconds. You can also release the stock brakes and hold Left Shift to add power. Tap A/D for small turns. With SAS off, at 3 m/s or below and 15% power, hold full yaw for half a second to engage the tiller progressively. Negative angles turn left. Release to centre. X selects idle. Hold B to brake.\n\n4  Depart. Line up, release brakes and press Z for full power. Compare current EAS on the left with the rotation cue on the right. Hold S at the cue and ease off near 10° pitch. Press G once climbing. Disarm individual reheats in the cockpit.\n\nNo N1? Check staging, control and fuel. If the stage was used, correct the fault and choose One-click cold start. Taxi button disabled? Check for ground speed at or below 3 m/s, all four HP valves OPEN and idle N1. Leave Walk mode, disconnect automation and release throttle keys.\n\nDisembark after parking. Shut down, select X and wait for N1 to stop. Select Walk to door 1L on the flight panel. Set the parking brake and open 1L. When the stairs arrive, face outside and hold W to descend. Choose a crew member for EVA or use S to return. The lavatories are behind the centre exits. Click the panels or edge handles.\n\nC enters or leaves the cockpit. Choose Throttles to see the grips. Drag the window aside for access. Keys shown are KSP defaults."},
        {"油门与配平","按 C 进入驾驶舱，点看油门。左键沿滑槽拖动蓝灰色握把，四杆联动。两端白色按钮只断开自动油门。关闭自动驾驶和 SAS 后可左右键微调左侧三个配平轮。","Thrust and trim","Press C and select Throttles. Left-drag a blue handle to move all four. Press a white end button to disconnect automatic thrust alone. Disengage autopilot and SAS before adjusting pitch, roll and yaw trim with the two mouse buttons."},
        {"机头与起落架","选择 5 度机头并确认风挡罩收起。点轮形手柄收放起落架。点 N 使机构停在当前位置，再点 N 或手柄继续。绿箭头表示放下，红灯表示移动或指令不一致。TEST 测试灯具。","Nose and gear","Select 5 degrees and check visor travel. Click the wheel handle to command the gear. N pauses travel in neutral. Click N or the handle again to resume. Green arrows show down. Red indicates travel or a mismatch. Press TEST to check the lamps."},
        {"着陆灯与反推","顶板 EXT L 和 EXT R 独立收放灯体，LAND L 和 LAND R 分别通电。着陆后关自动驾驶和自动油门，收至慢车。两侧主轮承重且前进至少 18 米每秒时点小反推手柄。再次点击收起。","Landing lights and reverse","Use EXT L/R to deploy the lights and LAND L/R for power. After touchdown disengage AP and AT and select idle. With both main gear loaded and moving forward at least 18 m/s, click a small reverse handle. Click again to stow."},
        {"起飞与跨声速","起飞保持 5°，按需拨动主油门后方四个白色加力拨片。收轮后抬机头，等风挡罩锁定再进入跨声速。仿真在 M 0.95 至 1.70 允许跨声速加力。","Takeoff and acceleration","Use the 5-degree setting for takeoff and arm the four white reheat paddles as required. Raise the nose and lock the visor before transonic acceleration. The model permits transonic reheat between Mach 0.95 and 1.70."},
        {"巡航与进近","AUTO 配平随马赫数转移燃油。巡航时关加力。减速下降后检查配平转前，先用 5°，放轮和减速后再用 12.5°。","Cruise and approach","AUTO trim moves fuel with Mach number. Cruise dry. Confirm forward transfer in descent, then use 5 degrees first and 12.5 degrees after gear extension and deceleration."},
        {"仪表与灯光","遮光罩上的 AP 1 和 AP 2 接入仿真自动驾驶。INST 左键调亮，右键调暗。顶部的 FLOOD 和 CAB 分别控制驾驶舱泛光和客舱灯。","Instruments and lights","Use AP 1 or AP 2 on the glareshield to engage the simulation autopilot. Left-click INST to brighten its scale lighting and right-click to dim it. The overhead FLOOD and CAB switches control flight deck flood and passenger lights independently."},
        {"客舱与机组","用 Explore cabin 走动，按住右键转视角。默认关闭的驾驶舱门可以从两侧打开。机体面板可直接切换到飞行工程师座位。","Cabin and crew","Use Explore cabin to move and hold the right mouse button to look. Open the normally closed flight deck door from either side. The aircraft panel also opens the flight engineer view."}
    };

    static readonly string[,] A380Pages={
        {"驾驶舱与起动","在飞机库内单独放置 A380-841 并指派飞行员。关闭舱门，设置停车刹车。在机体面板检查四台发动机的燃油开关。","Flight deck and start","Place the A380-841 alone in the SPH and assign a pilot. Close the entrances and set the parking brake. Check all four fuel switches in the aircraft panel."},
        {"供电与引气","可选地面电源、电瓶及各发动机发电机。顶板按 APU MASTER 和 START，待转速升高后可分别接通 GEN 和 BLEED。系统页可检查供电、液压和增压。","Power and air","Select ground power, batteries and generators on the overhead. Select APU MASTER and START. After spool-up, select GEN and BLEED independently. Review electrical, hydraulic and pressure pages."},
        {"键盘与航班信息","点 PULL 展开键盘，用 INIT、NEXT、CLR、ENT 编辑航班号及四位字母机场代码。录入机场代码不会自动领航。","Flight entry","Pull out a keyboard. Use INIT, NEXT, CLR and ENT to enter the flight number and four-letter airport IDs. The two terminals share flight details. Airport IDs are for display only."},
        {"机舱设施","点座位入座，点屏幕切换航班信息。经济舱和高端经济舱可点击餐桌展开或收回，头等舱可点台灯。两侧与中间行李架可独立开合。","In the cabin","Select a seat and click its monitor to cycle flight information. Click a table in economy or premium economy to unfold or latch it. First has individual reading lamps. The side and centre lockers open separately."},
        {"客舱与登机","选择 Explore cabin。Walk 模式用 WASD 走动，按住鼠标右键改变视角。前后楼梯连接上下客舱，驾驶舱门默认关闭，可从两侧开启。","Cabin and boarding","Select Explore cabin. Use WASD in Walk mode and drag with the right mouse button to look. The forward and aft stairs link the decks. Open the normally closed flight deck door from either side."},
        {"地面与反推","飞机共有五组起落架。低速时机身主轮后轴随前轮转向。内侧两台发动机有反推。滑梯须在停机、放轮并设好刹车后通过地面服务展开。","Ground operation","Five landing-gear assemblies support the aircraft. The body-gear rear axles steer at taxi speed. The inboard engines carry the reversers. Deploy slides through Ground services with the aircraft stopped, gear down and parking brake set."},
        {"飞行与仪表","遮光罩可调整空速、航向、高度并启用模组自动驾驶。下方舱门、飞行操纵和起落架按钮切换相应 ECAM 页面。","Flight controls and displays","Use the glareshield to select speed, heading and altitude and engage the simulation autopilot. Use the ECAM keys to view the door, flight control and wheel indications."}
    };

    void DrawTutorial()
    {
        if (!tutorialVisible) return;
        if (!Application.isFocused || !OwnsActiveCommand() || vessel.packed)
        {
            CloseTutorial();
            return;
        }
        FitGuide();
        LockGuideMouse(GuideCapturesInput);
        int id = GetInstanceID() ^ 0x3A51C73;
        guideRect = GUI.Window(id, guideRect, GuideWindow, "ReVehicles   /   "+JetModel.Title(aircraft));
        FitGuide();
    }

    void GuideWindow(int id)
    {
        float w = guideRect.width, h = guideRect.height;
        if (guideBody == null)
        {
            guideBody = new GUIStyle(GUI.skin.label) { wordWrap = true, fontSize = 15,
                alignment = TextAnchor.UpperLeft, richText = false };
            guideTitle = new GUIStyle(guideBody) { fontSize = 18, fontStyle = FontStyle.Bold };
        }
        if (GUI.Button(new Rect(w-94, 26, 80, 26), guideChinese ? "English" : "中文"))
        {
            guideChinese = !guideChinese;
            RVText.Set(guideChinese);RefreshLabels();
            guideScroll = Vector2.zero;
        }
        int col = guideChinese ? 0 : 2;
        var pages=Is388?A380Pages:IsConcorde?ConcordePages:IsJumbo?JumboPages:Is787?Pages789:Is777?Pages777:IsTwinBoeing?Pages757:airbus?AirbusPages:GuidePages;
        int count = pages.GetLength(0);
        guideIndex=Mathf.Clamp(guideIndex,0,count-1);
        GUI.Label(new Rect(14, 25, w-112, 30), (guideIndex+1) + " / " + count + "   " +
            (IsIntercontinental&&guideIndex==0?(guideChinese?"747-8 入门":"747-8 basics"):IsTwinBoeing&&guideIndex==0?JetModel.Title(aircraft)+(guideChinese?" 入门":" basics"):
            airbus&&guideIndex==0&&guideChinese?JetModel.Title(aircraft)+" 入门":pages[guideIndex,col]), guideTitle);
        float innerWidth = Mathf.Max(1, w-52);
        string guideText=pages[guideIndex,col+1];
        if(IsTwinBoeing&&guideIndex==0)guideText=string.Format(System.Globalization.CultureInfo.InvariantCulture,
            guideText,JetModel.Capacity(aircraft)-2);
        if(aircraft==Airliner.B77W&&guideIndex==1)guideText+=guideChinese?
            "\n\n可点击头等舱和公务舱座位旁的套间隔断手柄。":
            "\n\nFirst and business suites have clickable privacy-panel handles.";
        if((Is757Long||Is767&&!Is762)&&guideIndex==3)guideText+=guideChinese?
            "\n\n同侧两个翼上出口共用一副离翼滑梯。展开前请收扰流板并回中操纵。":
            "\n\nThe two hatches on each wing share one off-wing slide. Stow spoilers and centre the controls first.";
        if(Is767&&guideIndex==1)guideText+=guideChinese?
            "\n\n767 客舱有左右两条通道。登机口和舱区分隔处可横穿，翼上出口位于客舱中部。主舱门先向内解锁，再向上收入舱顶。":
            "\n\nThe 767 has two aisles. Use the cross-aisles at the vestibules and cabin dividers. The overwing exits are in the middle of the cabin. The main doors move inward before rising into the ceiling.";
        if((Is388||Is333||Is777)&&guideIndex==0){
            guideText+=guideChinese?
                "\n\n按空格启用发动机所在分级。按 C 后点看油门，左键拖动手柄，松手保持推力。按油门外侧按钮可以单独解除自动推力。再切到驾驶盘或侧杆，下拉抬头，左右拖动滚转。红钮解除自动驾驶。":
                "\n\nActivate the engine stage with Space. Press C and choose Throttles. Drag a lever with the left button and release to hold power. The lever end button releases automatic thrust alone. Switch to Yoke or Sidestick and pull down to pitch up. Drag sideways to bank. The red grip button disengages autopilot.";
            guideText+=guideChinese?
                "\n\n继续切到自动驾驶面板。左键增加，右键减少，按住旋钮连调。先在空中启用 AP 再调节目标。速度指令使用地速，V/S 限制爬升率。":
                "\n\nContinue to MCP or FCU. Left-click to increase and right-click to decrease. Hold a dial to repeat. Engage AP in flight before selecting targets. Speed commands use ground speed and V/S limits the vertical rate.";
            if(Is777)guideText+=guideChinese?
                "\n\n从 MCP 再切到俯看操纵台。左侧是减速板，右侧是襟翼。左键沿轨道拖动到卡位。按油门外侧深色按钮解除自动油门。":
                "\n\nContinue from MCP to Pedestal. Drag the speed brake on the left and flaps on the right between detents. The dark button at either end of the thrust levers disconnects autothrottle.";
            if(Is388)guideText+=guideChinese?"再点看灯光开关可以操作顶板拨杆。":" Select Light switches to operate the overhead toggles.";
        }
        var body = new GUIContent(guideText);
        if(IsIntercontinental){
            if(guideIndex==0)body.text=guideChinese
                ?"飞机库内搜索 747-8 Intercontinental，单独放置并安排飞行员。两层合计 364 个乘客席。刹车并将油门归零，然后打开 Flight deck。"
                :"Place the 747-8 Intercontinental alone and assign a pilot. There are 364 passenger seats on two decks. Set the brakes, close the throttle, then open Flight deck.";
            if(guideIndex==4)body.text+=guideChinese
                ?"\n\n747-8 的洁净构型上限为 365 节校准空速和马赫 0.90。"
                :"\n\nThe 747-8 clean limits are 365 kt CAS and Mach 0.90.";
        }
        bool classic=aircraft==Airliner.A321Ceo;
        if(classic){
            if(guideIndex==0)body.text=guideChinese
                ? "在飞机库搜索 A321-231，单独放置并指派飞行员，通过右键菜单打开 Flight deck。两台 IAE V2533-A5 合计起飞推力 281.12 千牛。模型按运营空重 48.5 吨估算，无附加油箱时可用燃油 18.6045 吨。驾驶舱 2 席，头等舱 16 席，经济舱 169 席。"
                : "Place the A321-231 alone in the SPH, assign a pilot and open Flight deck from the part menu. The two IAE V2533-A5 engines provide 281.12 kN of rated takeoff thrust. The model assumes 48.5 t operating empty and 18.6045 t of fuel without auxiliary tanks. There are two pilot seats, 16 first-class seats and 169 economy seats.";
            if(guideIndex==1)body.text+=guideChinese
                ? "\n\n按 ALL 切换系统页。上下 ECAM 亮度旋钮可分别调节，左键增亮，右键调暗。T.O CONFIG 检查舱门、起落架、襟翼、减速板和驻车刹车。没有外接压力数据时，发动机压力比显示 XX。"
                : "\n\nPress ALL to cycle system pages. Left-click either ECAM knob to brighten its display or right-click to dim it. T.O CONFIG checks doors, gear, flaps, speed brakes and parking brake. An XX indication means engine pressure ratio data is unavailable.";
            if(guideIndex==2)body.text+=guideChinese
                ? "\n\n起飞可使用 1+F、2 或 3。低速选择 1+F 时缝翼 18°、襟翼 10°，接近 210 节等效空速后自动收回襟翼。FULL 时缝翼 27°、襟翼 25°。"
                : "\n\nUse 1+F, 2 or 3 for takeoff. At low speed, 1+F gives 18° slats and 10° flaps. The flaps retract automatically near 210 kt equivalent airspeed. FULL gives 27° slats and 25° flaps.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n座位图保留了第 9 排右侧乘务员位置和第 22、23 排通往出口的空间。点击附近的遮光板或前排座椅上的桌板。机翼前后的两对紧急出口固定，前后端共四扇舱门可操作。"
                : "\n\nRow 9 leaves space for an attendant on the right. Rows 22 and 23 leave room for the exit path. Click nearby window shades or trays on the seat ahead. The two pairs of intermediate exits are fixed. The four end doors operate individually.";
        }
        if(aircraft==Airliner.A318){
            if(guideIndex==0)body.text=guideChinese
                ? "在飞机库搜索 A318-112，单独放置飞机后从部件菜单打开 Flight deck。驾驶舱 2 席，头等舱 8 席，经济舱 99 席。两台 CFM56-5B9/P 合计额定起飞推力 207.28 千牛。参考运营空重 38.818 吨，满油另加 19.004 吨。WV005 参考最大着陆重量为 57.5 吨，满油时空机已略高于此值。"
                : "Search for A318-112 and place it alone. Open Flight deck from the part menu. There are two pilot seats, eight first-class seats and 99 economy seats. The CFM56-5B9/P pair is rated at 207.28 kN. Reference operating empty mass is 38.818 t, plus 19.004 t of fuel when full. This exceeds the 57.5 t WV005 landing reference even before payload.";
            if(guideIndex==2)body.text+=guideChinese
                ? "\n\n1+F 时缝翼 18°、襟翼 10°。起飞加速到约 210 节等效空速后襟翼自动收回。FULL 时缝翼 27°、襟翼 40°。"
                : "\n\n1+F gives 18° slats and 10° flaps. During acceleration the flaps retract at about 210 kt equivalent airspeed. FULL gives 27° slats and 40° flaps.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n最后一排仅有左侧 19A、19B、19C。第 7 和 8 排之间可横移至固定出口。点击窗框和前排椅背桌板操作，部件菜单可调客舱亮度。"
                : "\n\nThe last row has only 19A, 19B and 19C on the left. Cross between rows 7 and 8 to reach the fixed exit. Click the shades and seatback trays to use them. Adjust cabin brightness in the part menu.";
            if(guideIndex==5)body.text=guideChinese
                ? "选装陡峭进近由玩家手飞，最大参考下滑角 5.5°，不会自动捕获下滑道或拉平。发动机运行，空中高于 30 米，先收减速板，在顶板或部件菜单开启 STEEP APPR。断开自动驾驶，放下起落架和 FULL 襟翼，等效空速不超过 177 节时选减速板 FULL，在最后进近前确认 ACTIVE。参考速度比常规进近增加 8 节。\n\n只有 3、4 号扰流板对称升至 30°。画面在约 117 和 90 英尺提示 STANDBY，85 英尺收至 8°，63 英尺提示 FLARE。收油门手动拉平，两侧主轮接地后自动展开地面扰流板。复飞时加大油门并确认收回减速板。读档后需重新预选。"
                : "Fly manually. The optional steep approach aids slopes up to 5.5° without tracking a glide path or flaring automatically. Above 30 m with engines running and speed brakes stowed, select STEEP APPR overhead or in the part menu. Disconnect AP, lower gear and select FULL flaps. At or below 177 kt EAS set speed brakes FULL and confirm ACTIVE before final. Add 8 kt to the usual reference speed.\n\nPanels 3 and 4 extend to 30°. Visual STANDBY cues appear at 117 and 90 ft. At 85 ft the panels retract to 8°. FLARE appears at 63 ft. Idle and flare manually. Both mains loaded at idle deploy ground spoilers. For a go-around, advance thrust and confirm speed brakes retracted. Re-arm after reloading.";
        }
        if(airbus&&!JetModel.IsCeo(aircraft)){
            if(aircraft==Airliner.A319Neo&&guideIndex==0)body.text=guideChinese
                ? "在飞机库搜索 A319neo，单独放置 A319-151N，指派飞行员并在部件菜单打开 Flight deck。驾驶舱 2 席，经济舱 26 排共 156 席。两台 LEAP-1A24 合计额定起飞推力 213.6 千牛。参考运营空重 41.625 吨，满油另加 18.636 吨。WV055 参考最大起飞重量为 75.5 吨，最大着陆重量为 63.9 吨。"
                : "Search the SPH for A319neo. Place the A319-151N alone, assign a pilot and open Flight deck from the part menu. It seats two pilots and 156 economy passengers in 26 rows. The LEAP-1A24 pair is rated at 213.6 kN. Reference operating empty mass is 41.625 t with 18.636 t of fuel when full. WV055 reference limits are 75.5 t at takeoff and 63.9 t at landing.";
            if(guideIndex==1)body.text+=guideChinese
                ? "\n\n两侧外部的 PFD/ND XFR 按钮各自交换本侧的飞行和导航画面。ECAM/ND XFR 旋钮选 CAPT 或 F/O，把系统页转至对应的导航屏，选 NORM 恢复。"
                : "\n\nUse the outboard PFD/ND XFR button on either side to swap that pilot's flight and navigation displays. Turn ECAM/ND XFR to CAPT or F/O to route the system page to that pilot's navigation display. NORM restores the usual layout.";
            if(aircraft==Airliner.A319Neo&&guideIndex==4)body.text+=guideChinese
                ? "\n\n沿第 10 排前后两条横向通道可到达固定翼上出口。点击遮光板和椅背桌板操作。第 9、10、26 排的椅背没有桌板。部件菜单可调客舱亮度。"
                : "\n\nCross ahead of or behind row 10 to reach the fixed overwing exits. Click a window shade or seatback table to move it. Seatbacks in rows 9, 10 and 26 have no tables. Adjust cabin brightness from the part menu.";
        }
        if(airbus&&aircraft!=Airliner.A320Ceo){
            if(aircraft==Airliner.A319&&guideIndex==0)body.text=guideChinese
                ? "在飞机库搜索 A319-112，单独放置飞机并指派飞行员。通过右键菜单打开 Flight deck。CFM56-5B6 双发，参考运营空重 39.725 吨，标准油箱可装约 19.004 吨燃油。驾驶舱 2 席，前两排 8 席，经济舱 116 席。第 22 排只有右侧 22E 和 22F。"
                : "Place the A319-112 alone in the SPH, assign a pilot and open Flight deck from the part menu. It has two CFM56-5B6 engines, a reference operating empty mass of 39.725 t and 19.004 t of usable fuel. There are two pilots, eight seats in the first two rows and 116 economy seats. Row 22 has only 22E and 22F on the right.";
            if(guideIndex==1)body.text+=guideChinese
                ? "\n\n每台 RMP 的同轴旋钮左半调 1 MHz，右半调 25 kHz。左键增加，右键减少。双箭头交换工作和备用频率。任一音频台的前两颗话筒键选择塔台发送用的 VHF 1 或 2。INTEG 调显示亮度。SYS 启用雷达面板，TILT 调俯仰。WX NO DATA 表示没有模拟气象回波。"
                : "\n\nOn either RMP, use the left half of the knob for 1 MHz steps or the right half for 25 kHz. Left-click to increase, right-click to decrease. Swap active and standby with the double arrow. Select VHF 1 or 2 for tower calls on either audio panel. INTEG dims the screens. SYS powers the radar panel and TILT sets its angle. WX NO DATA means weather returns are unavailable.";
            if(aircraft==Airliner.A319&&guideIndex==4)body.text+=guideChinese
                ? "\n\n左键点击客舱窗帘开关遮光板。1L 登机梯默认启用。完全关闭 1L 后，可在右键菜单或 Flight deck 切换 1L stairs。开门时先开门再展梯，关闭时先收梯再关门，全程约 12 秒。飞机移动时会加速收回。登机梯只供观看，不提供碰撞支撑。"
                : "\n\nClick a cabin window to move its shade. The 1L stairs are selected by default. With 1L fully shut, change 1L stairs from the part menu or Flight deck. The door opens before the stairs deploy and closes after they retract. Allow 12 seconds each way. Unsafe motion triggers fast retraction. These stairs have no walkable surface.";
        }
        if(airbus){
            if(aircraft==Airliner.A320Ceo&&guideIndex==0)body.text=guideChinese
                ? "在飞机库搜索 A320-214，单独放置带翼尖围板的 CFM56-5B4 机型，指派有控制权限的飞行员。通过右键菜单打开 Flight deck。驾驶舱 2 席，前 3 排 12 个客座，后 23 排 138 个客座。参考运营空重为 41.244 吨，标准油箱可装约 19.004 吨燃油。"
                : "Search the SPH for A320-214 with wingtip fences and CFM56-5B4 engines. Place it alone, assign a pilot and select Flight deck from the part menu. There are two pilot seats, 12 passenger seats in three forward rows and 138 in the next 23 rows. Reference operating empty mass is 41.244 t with room for 19.004 t of fuel.";
            if(guideIndex==1)body.text+=guideChinese
                ? "\n\n用中央面板上的 ENG、DOOR、WHEEL、F/CTL 和 STS 切换系统显示页。点击 CHRONO 操作计时器。左右驾驶位的桌板可分别收放。"
                : "\n\nUse ENG, DOOR, WHEEL, F/CTL and STS on the centre panel to select a system page. Click CHRONO to operate the timer. Each pilot has a separate retractable table.";
            if((aircraft==Airliner.A319||aircraft==Airliner.A319Neo||aircraft==Airliner.A320Neo)&&guideIndex==2)body.text+=guideChinese
                ? "\n\n地面低速选择 1 时，1+F 放出 18° 缝翼和 10° 襟翼。加速至约 210 节等效空速时襟翼自动收回，缝翼保持伸出。FULL 时缝翼 27°，襟翼 40°。"
                : "\n\nAt low taxi speed, selecting 1 gives 1+F with 18° slats and 10° flaps. Near 210 kt equivalent airspeed the flaps retract automatically while the slats remain out. FULL gives 27° slats and 40° flaps.";
            if(aircraft==Airliner.A320Ceo&&guideIndex==2)body.text+=guideChinese
                ? "\n\n低速选择 1 时，1+F 放出 18° 缝翼和 10° 襟翼。加速至约 210 节等效空速后，襟翼自动收回，缝翼保持伸出。FULL 时缝翼 27°，襟翼 35°。"
                : "\n\nAt low speed, selecting 1 gives 1+F with 18° slats and 10° flaps. At about 210 kt equivalent airspeed, flaps retract automatically while the slats remain out. FULL gives 27° slats and 35° flaps.";
        }
        if(aircraft==Airliner.A321Xlr){
            if(guideIndex==0)body.text=guideChinese
                ? "在飞机库单独放置 A321XLR，指派飞行员并在部件菜单打开 Flight deck。2 名飞行员、14 个商务座和 168 个经济座。坐下后点击前方屏幕，可依次查看飞行信息、关闭屏幕、返回欢迎页。按维修重量估算空机 54.5 吨，默认燃油 27.2 吨。每席含行李按 100 千克估算，全员登机约 100.1 吨。最大起飞 101 吨，着陆 79.2 吨。满载乘员时请勿直接加满油。"
                : "Place the A321XLR alone in the SPH. Assign a pilot and open Flight deck from the part menu. Two pilots, 14 business seats and 168 economy seats. While seated, tap the screen for flight data, then again to blank it and once more to restore the welcome page. The model uses 54.5 t maintenance mass as a dry estimate. With 27.2 t default fuel and 100 kg per occupied seat including bags, full occupancy gives about 100.1 t. Check the 101 t takeoff and 79.2 t landing limits. Reduce payload before filling all tanks.";
            if(guideIndex==1)body.text+=guideChinese
                ? "\n\n点 FUEL 查看双翼、中央、后中央 RCT 与前附加 ACT 油量。五箱可用 39,612 升，约 31.10 吨。模拟中，起飞后 RCT 和 ACT 自动向中央油箱转输，中央油箱向两翼供油，再由翼箱供发动机。右键菜单中的重心为估算值。"
                : "\n\nPress FUEL to check both wings, centre, rear centre tank (RCT) and forward ACT. Usable capacity is 39,612 L or about 31.10 t. The simulation transfers RCT and ACT fuel to the centre in flight. The centre replenishes the wings, which feed the engines. The part menu gives an estimated centre of gravity.";
            if(guideIndex==2)body.text+=guideChinese
                ? "\n\n地面低速选择 2 或 3 时使用起飞襟翼 16° 或 23°。离地后将手柄收至 1 或 0，再选 2 或 3 时使用进近襟翼 14° 或 26°。FULL 为 27° 缝翼和 34° 襟翼，参考限速 180 节。以 CAS KT 校准空速为准。收轮不得超过 220 节，放轮不得超过 250 节。起落架放下后，以 280 节或马赫 0.67 中先达到者为限。"
                : "\n\nSelect 2 or 3 at low taxi speed for 16° or 23° takeoff flaps. After liftoff, retract to 1 or clean before using 2 or 3 for 14° or 26° approach flaps. FULL is 27° slats and 34° flaps with a 180 kt reference limit. Use CAS KT. Retract below 220 kt and extend below 250 kt. With gear down stay below 280 kt and Mach 0.67.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n商务舱为第 1 至 7 排 A、F，斜向过道。经济舱第 21 至 48 排，每排 6 席。第 28 排前后可通往固定翼上出口。点击遮光板或椅背小桌板操作，客舱灯光亮度可在部件菜单调整。"
                : "\n\nRows 1–7 have A and F suites angled toward the aisle. Rows 21–48 have six economy seats each. Cross ahead of or behind row 28 to reach the fixed overwing exits. Click a shade or seatback table to operate it. Adjust cabin lighting from the part menu.";
        }
        if(aircraft==Airliner.A321Acf && guideIndex==0)body.text=guideChinese
            ? "在飞机库搜索 A321neo，单独放置 A321-251NX ACF，指派有控制权限的飞行员，再通过右键菜单打开 Flight deck。驾驶舱 2 席，商务舱 16 席，经济舱 190 席。即使没有显示乘员模型，已分配的座位仍由该乘员占用。模组空重 52 吨，标准油箱满载燃油约 18.51 吨。"
            : "Search the SPH for A321neo. Place the A321-251NX ACF alone, assign a pilot and open Flight deck from the part menu. Two pilot seats, 16 business seats and 190 economy seats are available. Assigned seats stay occupied even if the crew model is missing. This model weighs 52 t empty and carries 18.51 t of fuel without additional centre tanks.";
        if(aircraft==Airliner.A321Acf && guideIndex==2)body.text+=guideChinese
            ? "\n\n地面低速选择 1 时，1+F 同时伸出缝翼和襟翼。加速到约 210 节等效空速，襟翼自动收回，仅保留缝翼。空中从 0 选 1 通常只放缝翼。FULL 时缝翼 27°，襟翼 34°。"
            : "\n\nAt low taxi speed, selecting 1 gives 1+F with both slats and flaps. Near 210 kt equivalent airspeed the flaps automatically retract, leaving the slats out. Selecting 1 from 0 in flight normally extends only the slats. FULL gives 27° slats and 34° flaps.";
        if(aircraft==Airliner.A321Acf && guideIndex==4)body.text+=guideChinese
            ? "\n\n第 26 排靠窗位置是折叠乘务员座椅。该排仅提供 B、C、D、E 四个客座。第 3 号门的横向过道可探索，门扇固定。"
            : "\n\nRow 26 has passenger seats B, C, D and E. Foldaway crew seats take the window positions. You can explore the cross aisle at door 3, but these exit panels are fixed.";
        if(aircraft==Airliner.B732){
            if(guideIndex==0)body.text=(guideChinese
                ? "选择 737-200 Advanced，驾驶舱 2 席，头等舱 14 席，经济舱 88 席。两台 JT8D-17 合计起飞推力 142.34 千牛。运营空重 29.620 吨，含后货舱辅助油箱的燃油容量为 18.143 吨。\n\n"
                : "Select the 737-200 Advanced with two pilots, 14 first-class seats and 88 economy seats. The two JT8D-17 engines provide 142.34 kN combined takeoff thrust. Operating empty mass is 29.620 t. Fuel capacity including the aft auxiliary tank is 18.143 t.\n\n")+body.text;
            if(guideIndex==3)body.text+=guideChinese
                ? "\n\n第 1 排只设右侧 D、F 座。第 18 和 19 排左侧为 A、C 座。第 8 和 9 排之间可降低视点走到固定翼上出口。就座后可操作遮光板和前排椅背桌板。部件菜单可调客舱亮度。"
                : "\n\nRow 1 has seats D and F only. Rows 18 and 19 have A and C on the left. Lower your viewpoint between rows 8 and 9 to reach the fixed overwing exit. Click nearby shades and trays when seated. Set cabin brightness in the part menu.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n两侧空速表左下旋钮控制参考游标。左键从 80 节开始，每次调高 5 节，最高 450 节。右键调低，低于 80 节时收起。正驾驶时钟下的 LIGHTS TEST 点亮警告和反推指示灯 3 秒，机构保持原位。CHR 启动、暂停或归零。点电台备用频率左右两侧减、加 25 kHz，按交换键切换工作频率。"
                : "\n\nLeft-click the knob below either airspeed indicator to show a reference at 80 kt, then raise it in 5 kt steps to 450. Right-click to lower or hide it. LIGHTS TEST below the captain's clock lights warnings and reverser indicators for three seconds without moving the buckets. CHR starts, pauses and resets each timer. Click either side of standby to tune by 25 kHz, then swap to make it active.";
            if(guideIndex==5)body.text+=guideChinese
                ? "\n\n本模组的地面反推需要双主轮承载、起落架放下、发动机运行、舱门关闭。断开自动驾驶，收油门至 3% 以下，向前滑跑至少 18 米/秒时点反推手柄或部件菜单 Toggle reverse thrust。等反推斗全开后自动加力。低于 31 米/秒逐渐减力，降至 12 米/秒自动收回。再次点击、加油门或主轮离地也会收回。收回且转速下降后才恢复正推。"
                : "\n\nFor simulated ground reverse, keep both main wheels loaded, gear down, engines running and doors shut. Disconnect CMD and idle the throttle. Above 18 m/s forward, click the reverse handles or Toggle reverse thrust in the part menu. Power rises after the buckets open, tapers below 31 m/s and cancels at 12 m/s. Click again, advance the throttle or lift a main wheel to cancel. Forward power returns once stowed and spooled down.";
        }
        if(aircraft==Airliner.B735){
            if(guideIndex==0)body.text=(guideChinese
                ? "选择 737-500。两台 CFM56-3B1 合计额定起飞推力 164.58 千牛。运营空重 31.311 吨，标准油箱可容纳 16.141 吨燃油。驾驶舱 2 席，头等舱 8 席，经济舱 100 席。\n\n"
                : "Select the 737-500 with two CFM56-3B1 engines rated at 164.58 kN combined. Operating empty mass is 31.311 t and fuel capacity is 16.141 t. There are two pilot seats, eight first-class seats and 100 economy seats.\n\n")+body.text;
            if(guideIndex==3)body.text+=guideChinese
                ? "\n\n在部件右键菜单中调节 Cabin brightness。第 9 排只有 B、C、D、E 四席。降低视点，从第 9 排后方横移到舷窗边，再向前走到固定翼上出口。"
                : "\n\nAdjust Cabin brightness in the part menu. Row 9 has seats B, C, D and E. Lower your view, cross behind row 9, then move forward along the wall to reach the fixed overwing exit.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n左右驾驶位各有 MAP 阅读灯和 CHART 图板调光旋钮。两者都有 0 至 4 档，左键调高，右键调低。点按试灯键，主警告、火警、自动驾驶、自动油门、FMC 和减速板指示灯亮 3 秒。起落架和前缘装置仍显示实际位置。"
                : "\n\nEach pilot has separate MAP and CHART controls with settings from 0 to 4. Left-click to raise the level and right-click to lower it. The lamp test lights MASTER CAUTION, FIRE WARN, A/P, A/T, FMC and SPEED BRAKE for three seconds. Gear and leading-edge indications stay live.";
        }
        if(JetModel.ClEis(aircraft)){
            if(aircraft==Airliner.B734&&guideIndex==0)body.text=(guideChinese
                ? "选择 737-400，驾驶舱 2 席，前两排 8 席，经济舱 138 席。两台 CFM56-3B2 合计额定起飞推力 195.72 千牛。运营空重 33.189 吨，可用燃油 16.141 吨。\n\n"
                : "Select the 737-400 with two pilot seats, eight first-class seats and 138 economy seats. The two CFM56-3B2 engines are rated at 195.72 kN combined. Operating empty mass is 33.189 t and usable fuel is 16.141 t.\n\n")+body.text;
            if(aircraft==Airliner.B734&&guideIndex==3)body.text+=guideChinese
                ? "\n\n在部件右键菜单中调节 Cabin brightness。每侧有两个固定翼上出口。通过舱门通道时将视点降低到座椅头枕附近。"
                : "\n\nAdjust Cabin brightness in the part menu. Each side has two fixed overwing exits. Lower your view to headrest height to enter the exit paths.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n两侧 N1 旋钮只调参考标记，左键增加、右键减少。按 FF/USED 显示各发动机累计油耗，10 秒后恢复流量显示。停稳、设置刹车并关车后可按 RESET 清零。"
                : "\n\nLeft-click either N1 knob to raise its reference marker or right-click to lower it. FF/USED shows fuel used per engine for ten seconds. Park, set the brakes and shut down before pressing RESET to clear the totals.";
            if(aircraft==Airliner.B734&&guideIndex==5)body.text+=guideChinese
                ? "\n\n固定尾撬触地时显示 TAIL SKID。吸能芯压溃量和检查提示会随存档保留。停稳并让尾撬离地，设置刹车，关车并收油门，待 N1 降至 2% 以下，再在部件菜单选择 Inspect / replace tail skid。"
                : "\n\nTAIL SKID indicates a strike. The fixed skid retains any crushed cartridge travel and the inspection reminder across saves. Stop on the wheels with the skid clear, set the brakes, cut throttle and shut down. Wait for N1 below 2%, then select Inspect / replace tail skid in the part menu.";
        }
        if(JetModel.ClSeries(aircraft)){
            if(aircraft==Airliner.B733&&guideIndex==0)body.text=(guideChinese
                ? "选择 737-300。该机采用 28.88 米翼展的经典型机翼和两台 CFM56-3B1，合计额定起飞推力 177.93 千牛。驾驶舱 2 席，前两排 8 席，经济舱 120 席。运营空重 31.479 吨，标准油箱可装 16.141 吨燃油。\n\n"
                : "Select the 737-300 with the 28.88 m Classic wing and two CFM56-3B1 engines rated at 177.93 kN combined. It has two pilot seats, eight first-class seats in two rows and 120 economy seats. Operating empty mass is 31.479 t. Standard tanks hold 16.141 t of fuel.\n\n")+body.text;
            if(guideIndex==3)body.text+=guideChinese
                ? "\n\n点击窗框内侧移动遮光板。就座后可点击前排椅背上的小桌板。保持翼上应急出口通道畅通。"
                : "\n\nClick inside the window frame to move the shade. From your seat, click a tray on the seat ahead. Keep the overwing exit path clear.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n左右驾驶位的 EADI 和 EHSI 各有独立的亮度旋钮，左键调亮、右键调暗。按各侧地图键切换扇形和全罗盘显示。CHR 控制计时器。点击电台备用频率左右两侧减、加 25 kHz，按交换键切换工作频率。发动机油耗表按两台发动机均分实际消耗，以千克/小时显示。"
                : "\n\nLeft-click each pilot's EADI or EHSI brightness knob to brighten the display and right-click to dim it. Use the map key to switch between arc and full compass. CHR controls the timer. Click left or right on the standby radio to subtract or add 25 kHz. Press transfer to swap channels. Fuel flow in kg/h divides the actual consumption evenly between the engines.";
        }
        if(aircraft==Airliner.B736){
            if(guideIndex==0)body.text=(guideChinese
                ? "选择 737-600。驾驶舱 2 席，头等舱 8 席，经济舱 100 席。两台 CFM56-7B22 合计额定起飞推力 195.72 千牛。运营空重 36.378 吨，标准油箱可装 20.897 吨燃油。\n\n"
                : "Select the 737-600 with two pilot seats, eight first-class seats and 100 economy seats. The two CFM56-7B22 engines are rated at 195.72 kN combined. Operating empty mass is 36.378 t and standard fuel capacity is 20.897 t.\n\n")+body.text;
            if(guideIndex==3)body.text+=guideChinese
                ? "\n\n第 9 排只有 B、C、D、E 四席。降低视点，从这一排后方走到窗边，再向前走到固定翼上出口。就座后可点击遮光板或前排椅背上的桌板。在部件菜单中调节 Cabin brightness。"
                : "\n\nRow 9 has only B, C, D and E. Lower the viewpoint, cross behind this row and turn forward beside the windows to reach the fixed exit. From a seat, click a shade or a tray on the seat ahead. Adjust Cabin brightness in the part menu.";
            if(guideIndex==4)body.text+=guideChinese
                ? "\n\n两侧屏幕上方的 MAIN PANEL DUs 和 LOWER DU 旋钮左键顺时针、右键逆时针。主面板可切换主飞行、导航和发动机显示。选 INBD MFD 后按 ENG 或 SYS。两侧共享下屏，ENG PRI 优先于 ND，主发动机页转移后上中央屏熄灭。ENG 次级页按每台发动机显示千克/小时油耗。\n\n两个驾驶盘上的黄色滑块分别记录 6 项检查进度。左键前进，右键后退。每项仍需人工核实。"
                : "\n\nLeft-click a MAIN PANEL DUs or LOWER DU selector above either display pair to turn clockwise, or right-click for counterclockwise. Select INBD MFD and press ENG or SYS. Both pilots control the lower display. ENG PRI takes priority over ND. Moving the primary engine page blanks the upper centre display. The secondary ENG page shows fuel flow in kg/h per engine.\n\nEach yoke has a yellow slider for its six-item checklist. Left-click to advance and right-click to go back. Verify each item manually.";
        }
        if(aircraft==Airliner.B737 && guideIndex==0)body.text=(guideChinese
            ? "选择带原型低矮翼尖的 737-700 客机。驾驶舱 2 席，头等舱前 2 排共 8 席，经济舱后 20 排共 120 席。每侧有一个固定翼上出口。运营空重参考值 37.648 吨，可用燃油 20.897 吨。两台 CFM56-7B24 合计额定起飞推力 215.30 千牛。\n\n"
            : "Select the 737-700 passenger aircraft with the original low-profile tips. There are two pilots, eight first-class seats in two rows and 120 economy seats in 20 rows. Each side has one fixed overwing exit. Reference operating empty mass is 37.648 t with up to 20.897 t of fuel. The two CFM56-7B24 engines have a combined takeoff rating of 215.30 kN.\n\n")+body.text;
        if(aircraft==Airliner.B739 && guideIndex==0)body.text=(guideChinese
            ? "选择 737-900ERW。驾驶舱 2 席，客舱 35 排共 204 席。第 1 排只设左侧 A、B、C，第 27 排为 B 至 E，第 28 排为 A 至 E。模型采用波音公布的混舱参考空重 44.676 吨，标准油箱满油 20.897 吨，双发额定起飞推力 242.86 千牛。\n\n"
            : "Choose the 737-900ERW. There are two flight deck seats and 204 passenger seats in 35 rows. Only A to C are fitted in row 1, B to E in row 27 and A to E in row 28. This model uses Boeing's mixed-class baseline of 44.676 t empty, with 20.897 t of fuel in the standard tanks and 242.86 kN of combined takeoff thrust.\n\n")+body.text;
        if(aircraft==Airliner.B739 && guideIndex==3)body.text+=guideChinese
            ? "\n\n就座后点击附近的遮光板或前排椅背上的小桌板。应急出口通道内不设桌板。翼上和中后部应急出口固定。"
            : "\n\nFrom your seat, click a nearby shade or the tray on the seat ahead. Trays are omitted at evacuation paths. The overwing and aft mid-cabin exits are fixed.";
        if(aircraft==Airliner.B739 && guideIndex==4)body.text+=guideChinese
            ? "\n\n左右驾驶位可独立操作检查单和遮阳板。模组在起落架放下并且襟翼达到 25 时放下尾撬。TAIL SKID 表示尾撬触地，检查部件菜单中的状态。该装置采用可复位的弹簧阻尼近似，没有模拟真实吸能芯的永久损伤。"
            : "\n\nEach pilot can operate a checklist and visor. This model extends the skid with the gear down and flaps at 25 or greater. TAIL SKID indicates ground contact. Check skid status in the part menu. The simulated damper resets after a strike. Permanent cartridge damage is not modeled.";
        if((JetModel.PlainNg(aircraft)||aircraft==Airliner.B739) && guideIndex==4)body.text+=guideChinese
            ? "\n\n左键点击 ENG 或 SYS 打开下部显示页，再点当前页键熄屏。两侧 CHR 分别控制各自的计时器，依次启动、停止、归零。中央无线电面板上，点 STANDBY 左侧减 25 kHz，右侧加 25 kHz。点中间的传递键交换 ACTIVE 和 STANDBY。塔台请求始终使用 ACTIVE。"
            : "\n\nClick ENG or SYS to open a lower display page. Click the same key again to blank it. Each CHR button starts, stops and resets its own timer. Click left or right on the pedestal STANDBY control to subtract or add 25 kHz. The centre transfer key swaps ACTIVE and STANDBY. Tower requests always use ACTIVE.";
        if(aircraft==Airliner.B738 && guideIndex==0)body.text=(guideChinese
            ? "选择带融合式翼梢小翼的 737-800W。驾驶舱 2 席，头等舱 12 席，经济舱 148 席。第 13 排只设 B、C、D、E 座。飞机基准运营空重 41.412 吨，满油另加 20.897 吨。两台 CFM56-7B26 合计额定起飞推力 233.98 千牛。\n\n"
            : "Select the 737-800W with blended winglets. There are two pilot seats, 12 first-class seats and 148 economy seats. Row 13 has only B, C, D and E. Operating empty mass is 41.412 t, with up to 20.897 t of fuel. The two CFM56-7B26 engines have a combined takeoff rating of 233.98 kN.\n\n")+body.text;
        if((aircraft==Airliner.Max9&&guideIndex==3)||((Is787||Is777)&&guideIndex==1))body.text+=guideChinese
            ? "\n\n左前门与驾驶舱之间有洗手间。面向机头，点击左侧双折门，等门完全折起再进入。转身点击门扇或门边拉手关门。可使用水龙头、洗手液、纸巾、马桶盖和蓝色冲水键。取纸后点击洗手盆下方的废纸口丢弃。"
            : "\n\nLook forward from 1L. Click the folding lavatory door on the left before the flight deck. Wait for it to fold, then enter. Turn around and click the door or jamb handle to close it. Try the tap, soap pump, towels, lid and blue FLUSH switch. Drop a used towel into WASTE below the basin.";
        if((aircraft==Airliner.Max9&&guideIndex==3)||(IsConcorde&&guideIndex==7)||((Is787||Is777)&&guideIndex==1))body.text+=guideChinese
            ? "\n\n下机时在平地停稳，关车，轻按 X 收油门，等 N1 停转。在飞行面板选「步行至左前门 1L」，设好停车刹车并打开 1L。客梯就位后面向门外按 W 下梯，按 S 可退回。到梯脚后可选择乘员出舱。滑梯展开时不能使用客梯。"
            : "\n\nTo disembark, park on level ground, shut down, tap X and wait for N1 to stop. Select Walk to door 1L on the Flight panel. Set the parking brake and open 1L. Face outside and hold W to descend or S to back up. Choose a crew member and Go EVA at the foot. Stow slides first.";
        if((aircraft==Airliner.Max9||aircraft==Airliner.Max8)&&guideIndex==4)body.text+=guideChinese
            ? "\n\n中央操纵台后部有两部电台。左旋钮调 1 MHz，右旋钮调 25 kHz。左键增加，右键减少，双箭头交换工作与备用频率。按 MIC 选择发送电台，绿灯标出当前选择。点击任一 CDU 屏幕右下方的 6R 键向塔台请求放行。"
            : "\n\nFind the two radios on the aft pedestal. Use the left knob for 1 MHz and the right knob for 25 kHz. Left-click to increase and right-click to decrease. Use the double arrow to swap active and standby. Press MIC to transmit on that radio. Its green bar shows the selection. Use the bottom right line key (6R) on either CDU to request clearance.";
        if(IsMax&&guideIndex==4)body.text=(guideChinese
            ? "底栏依次点击看油门、看驾驶盘、看自动驾驶面板。用左右键调节旋钮，按住可以连续调节。左右座各有飞行指引、最低高度、气压、地图范围、米制高度和航迹显示。\n\n空中预选空速、航向和高度后按 CMD A 或 B。V/S 轮调节垂直速度，ALT HLD 保持当前高度。油门外端的按钮断开自动油门，仍可保持航向和高度。拨回 A/T ARM 恢复自动推力。压下 DISENGAGE 断开自动驾驶，再次接通前抬起。航线、盲降和气象雷达暂未接入。\n\n"
            : "Cycle Throttles, Yoke and MCP on the lower bar. Left-click to increase, right-click to decrease. Hold a dial to repeat. Each pilot has a flight director, radio minimums, pressure, range, metric altitude and flight path options.\n\nIn flight, preselect speed, heading and altitude, then press CMD A or B. Set V/S with the wheel. ALT HLD captures the present altitude. Either outboard throttle button releases automatic thrust while guidance stays on. Raise A/T ARM to resume. Lower DISENGAGE to disconnect and raise it before re-engaging. Route, ILS and weather radar functions are unavailable.\n\n")+body.text;
        if(Has737&&guideIndex==3)body.text=(guideChinese
            ? "握住驾驶盘外侧的双配平开关。关闭 SAS 和自动驾驶后，左键抬头配平，右键低头配平，按住连续调整。下方的圆钮断开自动驾驶。\n\n点击看油门。拖动右侧襟翼手柄选挡，前推收回，后拉放出。左侧减速板手柄有 DOWN、ARM、FLT、UP 四挡。着陆前可拖到 ARM。主轮接地且推力回慢车后自动升起，复飞加油会收回自动升起的板面。灯光与实际起落架行程同步。\n\n"
            : "Use the paired switches atop the outer horn with SAS and autopilot off. Left-click for nose-up trim and right-click for nose-down trim. Hold to repeat. The round button below disconnects the autopilot.\n\nSelect Throttles. Drag the right lever aft to extend flaps or forward to retract. The left speedbrake lever has DOWN, ARM, FLT and UP positions. Select ARM before landing for deployment on main wheel contact at idle. Forward thrust cancels automatic deployment. Gear lamps follow actual travel.\n\n")+body.text;
        if(max8 && guideIndex==0)body.text=(guideChinese
            ? "选择标准型 737 MAX 8。驾驶舱有两个座位，客舱前 3 排每排 4 座，后 25 排每排 6 座，共 162 个客座。模组空重 48 吨，满油另加 20 吨。\n\n"
            : "Select the standard 737 MAX 8. There are two pilot seats and 162 passenger seats, with three rows of four and 25 rows of six. This model weighs 48 t empty and carries up to 20 t of fuel.\n\n")+body.text;
        if(!IsConcorde&&guideIndex==0)body.text=(guideChinese?
            "按游戏的切换视角键（默认 C）进入机长座位，再按一次返回。用右键或中键拖动环视，滚轮缩放。左键操作开关，旋钮可右键反向调节。选择行走后用 WASD 移动，Q/E 升降。返回座位后恢复飞行操纵。\n\n点击底栏的“看油门”，可依次查看油门、驾驶盘或侧杆，737 MAX 还可查看自动驾驶面板，再转回前方。按住鼠标左键拖动驾驶盘握把或本座侧杆。向下拉抬头，左右移动滚转，松手交还操纵。沿滑槽拖动油门杆，或向上加油，向下收油，松手保持。自动油门接管时请先断开。\n\n在编辑器把发动机图标拖到需要的分级。收好滑梯，关好外舱门，在该级按分级键（默认空格）启动发动机。\n\n":
            "Use the stock camera mode key (default C) to enter or leave the captain seat. Drag with right or middle mouse to look, scroll to zoom and click to operate a control. Right-click a dial to decrease it. Choose Walk for WASD movement and Q/E height. Reseat to restore flight controls.\n\nUse Throttles on the lower bar to cycle through thrust levers, flight controls, the MAX mode panel if fitted and the forward view. Left-drag a wheel grip or your sidestick. Pull down for nose up, move sideways to bank and release to hand back control. Drag along the throttle track or up and down for all engines. Power stays set after release. Disconnect automatic thrust before moving the levers.\n\nDrag the engine icon to the desired stage in the editor. Repack slides, close the exterior doors and activate that stage with the stock staging key (default Space).\n\n")+body.text;
        if(!IsConcorde&&guideIndex==0){
            string start=guideChinese?
                "快速起飞（KSP）\n1  关好外舱门，收好滑梯，放下起落架停稳。右键机身选择“一键冷启动”。它会设刹车、收油门并启动发动机。也可直接按空格激活发动机分级。\n2  右键看 N1、净推力和起落架承重。冷启动会保持刹车。检查发动机转速和推力后点击原版刹车图标解除，推油门加速。起飞前确认减速板收回。\n3  按 C 进入驾驶舱，点机长复位。坐好后用默认 S 键或下拉驾驶盘、侧杆抬头。确认离地爬升后按 G 收轮，或在“起落架近景”单击黑色轮形握把。上拖收轮，下拖放轮，松手确认。机轮承重时手柄会回弹。\n\n":
                "Quick takeoff in KSP\n1  Stop with gear down, exterior doors closed and slides stowed. Right-click the aircraft and choose One-click cold start. It sets the brakes, closes the throttle and starts the engines. Space on the engine stage is a separate option.\n2  Check fan speed, net thrust and gear load. Cold start leaves brakes set. Confirm engine power, click the stock brake indicator to release and advance the levers. Stow the speed brake.\n3  Press C for the flight deck and select Captain to reset the view. When seated, pull the grip down or use pitch up (default S) to rotate. Once climbing, press G or choose Gear view and click the wheel-shaped handle. Drag up to retract or down to extend. Release to confirm. On the ground the handle springs back.\n\n";
            body.text=start+body.text;
        }
        bool concordeIntro=IsConcorde&&guideIndex==0;
        bool runwayIntro=concordeIntro&&part&&model&&vessel.ctrlState!=null&&w>=360&&h>=325&&
            (runActive||vessel.srfSpeed<15&&SupportedForStart);
        float fullHeight = guideBody.CalcHeight(body, innerWidth) + 10;
        guideScroll = GUI.BeginScrollView(new Rect(14,59,w-28,Mathf.Max(1,h-(runwayIntro?271:concordeIntro?164:131))), guideScroll,
            new Rect(0,0,innerWidth,fullHeight));
        GUI.Label(new Rect(0,0,innerWidth,fullHeight),body,guideBody);
        GUI.EndScrollView();
        if(runwayIntro)DepartureActions(w,h);
        else if(concordeIntro&&GUI.Button(new Rect(14,h-100,w-28,28),RVText.T("Throttles"))){
            int seat=walk.Active&&walk.Seat==1?1:0;
            panel=false;
            CancelPointer();
            if(walk.Show(model,seat))walk.FocusControls();
        }
        GUI.Label(new Rect(14,h-69,w-28,24),guideChinese
            ? "仅供 KSP 模组体验。尚未通过游戏试飞，禁止用于真实飞行。"
            : "KSP preview only. No in-game flight qualification. Never use for real flight.");
        float bw = (w-40)/3;
        if (GUI.Button(new Rect(12,h-40,bw,30),guideChinese ? "上一页" : "Previous"))
        {
            guideIndex = (guideIndex + count - 1) % count;
            guideScroll = Vector2.zero;
        }
        if (GUI.Button(new Rect(20+bw,h-40,bw,30),guideChinese ? "下一页" : "Next"))
        {
            guideIndex = (guideIndex + 1) % count;
            guideScroll = Vector2.zero;
        }
        if (GUI.Button(new Rect(28+2*bw,h-40,bw,30),guideChinese ? "关闭" : "Close")) CloseTutorial();
        GUI.DragWindow(new Rect(0,0,w,23));
    }

    static readonly string[,] Pages789=
    {
        {"787 Dreamliner 入门","在 SPH 单独放置飞机并分配飞行员。机上有两个驾驶位和 {0} 个客座。检查刹车、舱门和起飞重量。按空格激活发动机所在分级。按 C 进入驾驶舱，在下栏切换视角。左键拖油门手柄调推力，松手保持。按手柄外侧的按钮解除自动油门。拖驾驶盘下拉抬头，左右拖动滚转，松开回到当前操纵输入。",
         "787 Dreamliner basics","Place the aircraft first in the SPH and assign a pilot. There are two pilot stations and {0} passenger seats. Check brakes, doors and weight. Use Space on the engine stage. Press C and select Throttles below. Drag a grip with the left button and release to hold power. The dark end button disconnects autothrottle. Select Yoke and pull down for nose up. Move sideways to bank. Release to resume flight inputs."},
        {"舱内漫游与调光","选择 Explore cabin，再点 Walk。WASD 移动，Q/E 调整视点高度，右键或中键拖动视角。驾驶舱门默认关闭。窗下圆键上亮下暗，共五档。也可左击玻璃调暗、右击调亮。飞行面板可统一调暗或调亮全舱。点击座位、屏幕和行李架把手使用。",
         "Cabin, windows and flight deck","Select Explore cabin, then Walk. Use WASD, Q/E for eye height and right or middle drag to look. The flight deck door starts closed. Press the upper half to lighten or the lower half to darken. On the glass, left darkens and right lightens. Use Flight to dim or clear all windows. Click the seats, screens and bin handles to use them."},
        {"发动机、襟翼与抬头显示","关闭舱门并收好滑梯后，检查两侧燃油开关。俯看操纵台时，左侧拖动减速板，右侧拖动襟翼。点击 HUD 上臂锁扣收放反射镜。操纵盘外侧 HUD 键切换精简显示，头顶 HUD BRT 的中心切换自动亮度，左右键点外圈调亮或调暗。稳定离地后可接通 AP，调整高度、航向和地速。787 的起飞襟翼含 5、10、15、17、18、20 档。",
         "Engines, flaps and head-up displays","Close the doors and service any deployed slides before starting. Check both fuel switches. Select Pedestal to drag the speed brake on the left and flaps on the right. Click the arm latch to fold the HUD. The wheel switch declutters it. Press the overhead HUD BRT centre for auto or manual and click the rim with left or right mouse to adjust. Engage AP in stable flight to hold altitude, heading and ground speed. The 787 includes flap 5, 10, 15, 17, 18 and 20 takeoff detents."},
        {"电台、飞行管理键盘与顶板","俯看操纵台后依次切到电台、飞行管理键盘、灯光开关。左键调高频率，右键调低。右击 M1 至 M3 保存，左击调出。两侧键盘独立输入。RTE 页选择 FIELD 1 至 3，输入航班号、出发地和目的地，按 EXEC 确认。航线只作记录。启用 AP 或指引后，在 MCP 页依次输入地速（节）、航向（度）和高度（英尺）。点顶板拨杆切换灯光。",
         "Radios, CDU and overhead","Continue from Pedestal to Radios, CDU and Light switches. Left-click to increase frequency and right-click to decrease. Right-click M1 to M3 to store and left-click to recall. Each pilot has a scratchpad. Select RTE and FIELD 1, 2 or 3 for flight number, origin and destination. Type and press EXEC. The route is a record only. With AP or director on, use MCP for ground speed in knots, heading in degrees and altitude in feet. Click an overhead switch to select a light."},
        {"地面服务和灯具","停车、设刹车并等待风扇降速后，在 Ground services / slides 开门或布置滑梯。1 号门和 3 号门使用单道滑梯，2 号门和 4 号门使用双道滑梯。机场菜单可从 ReCivil 支持的停机坪和跑道出发。",
         "Ground services and lights","Park, set the brakes and wait for fan spool-down before operating the exits. Doors 1 and 3 have single-lane slides. Doors 2 and 4 have double-lane slides. The airport menu lists supported ReCivil runway and apron starts."}
    };

    static readonly string[,] Pages777=
    {
        {"777 入门","在 SPH 单独放置飞机并分配飞行员。机上有两处驾驶位和 {0} 个客座。打开驾驶舱面板，检查刹车、舱门和起飞重量。",
         "777 basics","Place the aircraft alone in the SPH and assign a pilot. There are two pilot stations and {0} passenger seats. Check the brakes, doors and takeoff weight before moving."},
        {"舱内漫游","点击 Explore cabin，再点 Walk。WASD 移动，Q/E 调整高度，按住右键或中键拖动观察。驾驶舱门默认关闭，可从两侧打开。点击座位、屏幕或行李舱把手使用。",
         "Cabin and flight deck","Select Explore cabin, then Walk. Use WASD and Q/E to move and change height. Drag with the right or middle button to look. The flight deck door starts closed and opens from either side. Click a seat, screen or overhead bin handle to use it."},
        {"发动机、高升力与自动驾驶","关闭门和滑梯，确认两侧燃油开关后开车。襟翼 1 先伸缝翼。大角度转弯时，主起落架后轴随鼻轮反向偏转。飞机稳定离地后可用 AP 接通高度、航向和地速保持。",
         "Engines, high lift and guidance","Service any deployed slides and close the doors before starting. Confirm both fuel switches. Flaps 1 extends the slats first. Main rear axles steer opposite the nose during tight turns. Engage AP only after the aircraft is stable airborne."},
        {"反推与配平","进近时把减速板拖到 ARM。主轮着陆后收油门，关自动驾驶和自动油门。两侧主轮都向前滚动且速度至少 18 米/秒时，左键点任一白色小提杆。再点一次收回。加油时先收反推并等待发动机降速。\n\n备用配平用左键抬头、右键低头。C 和 R 两路开关各自独立。左键先开红色护盖，再点切断。右键先恢复，再点合盖。同时切断两路将停用备用配平。",
         "Reverse and trim","Drag the speed brake to ARM on approach. Touch down, reduce to idle and disconnect AP and automatic thrust. With both mains rolling forward at 18 m/s or more, click either small reverse handle. Click again to stow. Forward power waits for stow and spool decay.\n\nOn ALTN PITCH TRIM use left for nose up and right for nose down. Each C and R switch has two steps. Left-click to lift its red guard, then again to cut out. Right-click to restore, then close. Cutting out both disables alternate trim."},
        {"灯具与地面服务","停稳、设刹车、关发动机并等待风扇降速后才可开门。3L 和 3R 使用离翼滑梯。展开前收扰流板、回中滚转操纵。机场面板支持 ReCivil 已提供的跑道和停机坪。",
         "Lights and ground service","Stop, set the brake, shut down and allow the fans to slow before operating exterior doors. Doors 3L and 3R use off-wing slides. Stow spoilers and centre roll controls before deploying them. ReCivil lists supported runway and apron starts."}
    };

    static readonly string[,] Pages757=
    {
        {"757-200 入门","在飞机库单独放置飞机并分配飞行员。机上有两个驾驶席及 {0} 个客座。右键打开 Flight deck，确认刹车、外舱门和起飞质量。",
         "757-200 basics","Place the aircraft alone in the SPH and assign a pilot. There are two pilot stations and {0} passenger seats. Open Flight deck from the part menu and check brakes, doors and takeoff mass."},
        {"客舱与驾驶舱","打开 Explore cabin，然后选择 Walk。使用 WASD 移动、Q/E 调节视点高度，按住鼠标右键或中键环顾。驾驶舱门默认关闭，两侧均可点击打开。点击客座、座椅屏幕或行李架进行操作。选择 Flight controls 恢复飞行按键。",
         "Cabin and flight deck","Select Explore cabin, then Walk. Use WASD, Q/E for eye height and right or middle drag to look. The flight deck door starts closed and opens from either side. Click a passenger seat, seat screen or overhead bin to use it. Select Flight controls to release the keys."},
        {"双发与自动驾驶","关闭外门并收好滑梯。启动前检查两个 FUEL 开关和 N1 指示。离地超过 45 米、飞行稳定且两台发动机运行时可接通 CMD。左键或右键点击速度、航向或高度旋钮设置目标。",
         "Engines and CMD","Service deployed slides and close exterior doors. Check both fuel switches and N1 indications. Engage CMD in stable flight above 45 m with both engines running. Left or right click the speed, heading or altitude knobs to adjust a target."},
        {"灯光与地勤","在灯光页切换各组灯具。刹车停稳、关车，等待风扇减速后打开指定外门。需要时在 Ground services / slides 选择并展开滑梯。出发前请回收滑梯并关闭舱门。ReCivil 可选择支持的跑道和停机坪。",
         "Lights and ground service","Select the desired groups in the lighting panel. Park, set the brakes, shut down and wait for fan spool-down before opening exterior doors. Select slides under Ground services / slides. Repack them and close doors before departure. ReCivil offers supported runway and apron locations."}
    };

    static readonly string[,] JumboPages =
    {
        {"747-400 入门","在飞机库搜索 747-400，单独放置整机并指派飞行员。两名驾驶员之外还有 299 个客座。右键机身打开 Flight deck。先刹车并将油门归零。默认燃油为 110 吨，满载时请核对重量。本教程只适用于游戏。",
         "747-400 basics","Place the 747-400 alone in the SPH and assign a pilot. It has two pilot positions and 299 passenger seats. Open Flight deck from the part menu. Set the brakes and close the throttle. Default fuel is 110 t. Check weight before departure. This guide applies only to the game."},
        {"登机与上层楼梯","选择 Explore cabin 从 2L 附近进入。开启步行后用 WASD 移动，Q/E 调节视点高度，Shift 加速，按住鼠标右键或中键环顾。沿 2L 横向通道靠近中线，面向机尾走上楼梯。到达上层后转向机头，沿走道前进，点击驾驶舱门打开。选择 Flight controls 恢复飞行操作。",
         "Boarding and stairs","Explore cabin starts near 2L. In walk mode use WASD, Q/E for eye height and Shift for speed. Drag with the right or middle button to look around. Move inboard along the 2L crossing and face aft to climb. Turn forward on the upper deck, follow the aisle and click the closed flight deck door. Select Flight controls to return keyboard input to the aircraft."},
        {"客舱与行李架","沿走道靠近行李架后点击盖板。选择座位坐下，点击屏幕切换信息。使用 Stand & walk 回到走道。客舱没有可用乘客模型时座位留空。",
         "Cabin and overhead bins","Approach a bin from the aisle and click its lid. Select a seat and click its screen to change the information shown. Use Stand & walk to return to the aisle. Seats remain empty if a compatible passenger model is unavailable."},
        {"四发与自动驾驶","在地面收好滑梯，关闭所有外舱门。检查中央操纵台四个燃油开关，启动发动机，逐台核对 N1。用鼠标左右键调节航向、速度和高度。起飞后保持稳定，离地超过 45 米，收起减速板，四台发动机 N1 都超过 17.5% 后再接通 CMD。",
         "Engines and CMD","Service any slides and close all exterior doors. Check the four fuel switches on the pedestal. Start the engines and check each N1. Adjust heading, speed and altitude using left and right clicks. For CMD, stabilize above 45 m with speed brakes stowed and all four engines above 17.5% N1."},
        {"襟翼与起落架","襟翼档位为 UP、1、5、10、20、25、30。1 档只放出前缘装置。各放出档位的参考上限依次为 280、260、240、230、205、180 节。起落架收放时注意 270 节和马赫 0.82 的限制。保持人工监控。",
         "Flaps and gear","The detents are UP, 1, 5, 10, 20, 25 and 30. Position 1 extends leading-edge devices only. The respective extended limits are 280, 260, 240, 230, 205 and 180 kt. Observe 270 kt and Mach 0.82 during gear travel. Monitor the aircraft throughout."},
        {"灯光与机场","灯光面板可独立切换航行灯、红色防撞灯、频闪灯、着陆灯、滑行灯、跑道转弯灯、机翼检查灯和尾标灯。滑行和转弯灯需要放下起落架。地勤面板可用机场代码打开 ReCivil 选址器，请核对停机坪和净空。",
         "Lighting and airports","Use the lighting panel for position, beacon, strobe, landing, taxi, turnoff, inspection and logo lights. Lower the gear for taxi and turnoff beams. From ground services enter an airport code to open the optional ReCivil selector. Check apron clearance before confirming."},
        {"应急滑梯","正常登机不用展开滑梯。停车，放下起落架，刹车，油门归零，关车并等待风扇减速。完全打开目标出口，再到 Ground services / slides 选中并展开。使用 3L 或 3R 前先收扰流板并回中操纵。出发前请让地勤回收滑梯并关闭舱门。",
         "Evacuation slides","Leave slides stowed for boarding. Stop on the gear, set brakes, close the throttle, shut down and wait for spool-down. Open the required exits fully. Select and deploy them under Ground services / slides. Centre controls and stow spoilers before using 3L or 3R. Use ground service to repack the slides before closing doors and departing."}
    };

    static readonly string[,] GuidePages =
    {
        {
            "准备与启动",
            "在沙盒存档的航天飞机机库中搜索 737，从 Pods 分类单独放置整机，安排至少一名有操纵权限的驾驶员后选择跑道发射。先确认轮子着地，开启刹车，油门归零。\n\n点工具栏飞机图标，或右键机身选择 Flight deck。确认机上有 LiquidFuel，关闭舱门，等 DOOR 提示消失。舱门全程约 5 秒，未完全关好无法启动。\n\n点 Engine start，观察 RUN 和 N1。零油门慢车目标为 18%。若回到 CUTOFF，检查燃油及所在天体的大气。发动机需要含氧大气且密度至少为 0.02 kg/m³。",
            "Prepare and start",
            "Use a sandbox save. In the spaceplane hangar, search Pods for 737. Place the aircraft alone, assign a pilot with control authority and launch on the runway. Confirm wheel contact, set brakes and cut throttle.\n\nOpen the aircraft toolbar icon or right-click the part and choose Flight deck. Verify LiquidFuel. Close the doors and wait for DOOR to clear. Full travel takes about five seconds. The engine switch needs fully closed doors.\n\nSelect Engine start. Look for RUN and an idle N1 target of 18%. If CUTOFF returns, check fuel and atmosphere. The engines need oxygen and a density of at least 0.02 kg/m³."
        },
        {
            "滑行与起飞",
            "先退出 Walk 模式，再用 KSP 的飞行按键。松开刹车，轻推油门，用偏航控制前轮方向。速度越高，前轮允许的转角越小。\n\n对正跑道，确认 Gear 为 100%、Speed brakes 为 0%。用 Flaps 行的 + 逐档放襟翼。挡位为 UP、1、2、5、10、15、25、30、40。MOVING 表示翼面仍在运动。\n\n平稳加油，保持直线。加速后轻柔抬头，确认正爬升再点 Gear 收轮，等待约 8 秒。逐档收襟翼，监控速度和升降率。当前模型没有经验证的抬轮速度。若出现 STALL，减小迎角并恢复速度。",
            "Taxi and take off",
            "Leave Walk mode before using KSP flight keys. Release brakes, add a little throttle and steer with yaw. Nosewheel authority decreases with speed.\n\nLine up with Gear at 100% and Speed brakes at 0%. Use + in the Flaps row. Select UP, 1, 2, 5, 10, 15, 25, 30 or 40. MOVING indicates that the surfaces have not reached the selected position.\n\nAdvance throttle smoothly. Keep straight and raise the nose gently after accelerating. Confirm a climb before selecting Gear up. Allow eight seconds. Retract flaps in steps while watching speed and vertical speed. No rotation speed has been validated. If STALL appears, reduce angle of attack and regain speed."
        },
        {
            "自动驾驶",
            "稳定飞行后，确认离地高度大于 45 m、发动机运转、扰流板收好、操纵轴回中。点 A/P HOLD CURRENT 或驾驶舱遮光板最右侧 OFF 窗。CMD 表示接通，系统捕获当前海拔高度、航向和水平地速，并按模型限制修正目标。\n\n接通后用面板的 + / - 调整 ALT（每次 100 m）、HDG（5°）、GS（5 m/s）。遮光板三个旋钮从左到右为速度、航向、高度，左键增加、右键减少。机上显示用节和英尺。\n\n点 A/P DISCONNECT 或 CMD 断开。任一姿态轴输入超过 40%、接近地面、速度异常、失速风险、开扰流板或失去动力时也会断开。留意状态行，断开后手动油门立即生效。本功能不提供自动着陆。",
            "Autopilot",
            "Stabilize above 45 m of terrain clearance with engines running, speed brakes stowed and flight axes centered. Select A/P HOLD CURRENT or click OFF at the far right of the glare shield. CMD confirms capture of altitude above sea level, heading and horizontal ground speed within model limits.\n\nUse the panel buttons for ALT (100 m), HDG (5°) and GS (5 m/s). The three knobs adjust speed, heading and altitude from left to right. Left-click to increase, right-click to decrease. Cockpit readouts use knots and feet.\n\nSelect A/P DISCONNECT or CMD to take over. More than 40% pitch, roll or yaw input, low clearance, unsafe speed, stall risk, speed brakes or loss of power can disconnect the system. Check the status line. Manual throttle resumes immediately. There is no autoland."
        },
        {
            "舱内探索与选座",
            "停稳飞机并刹车后点 Explore cabin。按住鼠标中键环视，Zoom + / - 调整视野。点 Walk 或 Stand & walk 后，W/S 前后走，A/D 横移，Q 降低视点，E 升高视点，按住 Shift 加速。走动期间飞行轴和油门会锁定。\n\n沿过道靠近空座，瞄准并单击入座。已被乘员占用的座位不可选。点 Stand & walk 起身。走到过道中央，从任一侧点击驾驶舱隔门或点 Open door。门扇遇阻会暂停，退开即可继续。穿过后点 Shut door。外舱门另有停车联锁。\n\n松开移动键和 Shift，点 Flight controls 恢复操纵，或 Exit view 退出。右键菜单的 View numpad keys 可禁用小键盘视角快捷键。",
            "Walk and choose a seat",
            "Park and set brakes, then select Explore cabin. Hold the middle mouse button to look around. Zoom + / - changes the field of view. Select Walk or Stand & walk. W/S moves forward and back, A/D moves sideways, Q lowers the view, E raises it and Shift speeds up walking. Walk mode locks flight axes and throttle.\n\nMove close to an empty seat, aim and click to sit. Occupied seats cannot be selected. Use Stand & walk to get up. Center yourself in the aisle. Click the flight deck door from either side or use Open door. Step clear if the door pauses. Use Shut door after passing. Boarding doors have a separate parking interlock.\n\nRelease movement keys and Shift before selecting Flight controls or Exit view. To disable keypad shortcuts, turn off View numpad keys in the part menu."
        },
        {
            "驾驶舱与通讯",
            "点 Captain、First officer、Cabin 切换机长、副驾和客舱。小键盘 1、3、5 同样切换，0 退出。8/2 前后，4/6 左右，7/9 降升视点。\n\n中键转头观察头顶板。舱灯、舱门和发动机开关从左到右排列。主仪表中央是起落架手柄。中央操纵台左侧为减速板，右侧襟翼杆靠后部分放出、靠前部分收起。红色手柄控制停车刹车。\n\n在 Flight deck 面板用 MHz 左右的按钮调当前发射频率，步进 25 kHz。点 Request clearance 发送请求。Tower offline 表示没有接入塔台服务，发送请求并不代表已收到许可。",
            "Cockpit and radio",
            "Choose Captain, First officer or Cabin. Keypad 1, 3 and 5 select the same views. Keypad 0 exits. Use 8/2 to move forward/back, 4/6 to move sideways and 7/9 to lower/raise the view.\n\nLook up with the middle mouse button. The overhead controls operate lights, doors and engines from left to right. Find the gear lever in the center of the main panel. The center pedestal has a speed brake on the left and flap lever on the right. Click the aft part to extend flaps or the forward part to retract. The red lever operates the parking brake.\n\nTune the active radio in 25 kHz steps beside the MHz readout on the Flight deck panel. Select Request clearance. Tower offline means no tower service is connected. A transmission alone is not clearance."
        },
        {
            "进近与着陆",
            "回到驾驶席，确认已恢复 Flight controls。先检查手动油门，主动断开自动驾驶，再对准跑道。通过油门和姿态逐渐减速、建立平稳下降，逐档放襟翼。\n\n提前点 Gear，等面板达到 100%。在离地不足 150 m、下降快于 2 m/s 且起落架未完全放下时可能看到 GEAR。不要等警报才检查。若失速、偏离跑道或下降不稳，停止进近并复飞。\n\n接近跑道时轻抬机头，减小下降率。主轮接地后平稳放下前轮，油门归零，再放减速板、使用 KSP 刹车并保持直线。转弯前先减速。",
            "Approach and landing",
            "Return to a pilot seat and check Flight controls. Check manual throttle before disconnecting the autopilot. Line up, reduce speed gradually with power and attitude, establish a steady descent and extend flaps in steps.\n\nSelect Gear early and wait for 100%. GEAR may appear below 150 m of clearance with a descent faster than 2 m/s and gear not fully extended. Check before the warning. Go around if the approach becomes unstable, the aircraft stalls or alignment is lost.\n\nRaise the nose gently near the runway to reduce descent rate. After main-wheel contact, lower the nose smoothly, cut throttle, deploy speed brakes and use KSP brakes while tracking straight. Slow down before turning."
        },
        {
            "停机与开门",
            "停在平地，保持刹车，收回减速板和襟翼。油门归零，点 Engine cutoff。观察 N1 下降，确认发动机已关。\n\n只有检测到有效轮地接触、地表速度低于 0.5 m/s、N1 低于 2%、油门低于 1% 时才可开门。点 L1、L2、R1、R2 单独开门，或点 Open all，等待约 5 秒。若条件失效，舱门会重新关闭。\n\n无法开门时，先检查飞机是否仍在滑动、轮子是否承重，再核对油门和 N1。再次启动前先点 Close all，等门完全关闭。拖动教程标题栏可移动窗口。本教程不会暂停游戏。",
            "Park and open doors",
            "Stop on level ground, set brakes and retract speed brakes and flaps. Cut throttle, select Engine cutoff and watch N1 fall. Confirm the engines are off.\n\nOpening requires loaded wheel contact, surface speed below 0.5 m/s, N1 below 2% and throttle below 1%. Select L1, L2, R1, R2 or Open all. Allow five seconds. Use the door handle or the exposed jamb to close that door. If conditions are lost the doors close again.\n\nIf the doors stay shut, check for creeping movement and wheel loading, then verify throttle and N1. Before restarting, select Close all and wait until fully closed. Drag this guide by its title bar to move it. Reading does not pause the game."
        },
        {
            "顶板和外部灯光",
            "在机长位抬头，或按住鼠标右键或中键向上看。顶板靠风挡的一排白色开关可以单独操作。LAND 控制两侧着陆灯，TAXI 控制前轮滑行灯，前轮未完全放下时滑行灯会熄灭。NAV 是左右航行灯，BEACON 是红色防撞灯。CABIN 控制客舱主照明和顶棚灯带。\n\nDOOR 和 ENGINE 沿用停机与舱门互锁。仪表板上的前轮和主轮指示灯在收放中显示 TRANS，到位后显示 DOWN。操纵盘外侧的红色按钮可以断开自动驾驶。",
            "Overhead and lights",
            "Look up from a pilot seat by dragging with the right or middle mouse button. Use the seven white switches nearest the windshield. LAND operates the two landing lights. TAXI illuminates the taxi beam only with the nose gear fully down. NAV controls the position lights and BEACON flashes the red anti-collision light. CABIN controls the cabin lights and ceiling wash.\n\nDOOR and ENGINE respect the parked-door interlock. The gear indicators show TRANS during travel and DOWN when extended. Use the red outboard control wheel button to disconnect the autopilot."
        },
        {
            "风场与兼容性",
            "在右键菜单查看 Aerodynamics。未安装其他气动模组时，由飞机自身计算升阻力。单装 ReAtmo 时，先用原版气动配合风力测试。机翼会读取已经施加的载荷。开启替换模式时，飞机仅抵扣已测得的部分机身阻力。\n\n安装 FAR 时，优先使用其风场。遇到冲突提示请勿起飞。自动驾驶保持水平地速，失速保护依据相对空气速度。强顺风时要留足空速余量。",
            "Wind and compatibility",
            "Read Aerodynamics in the part menu before takeoff. Without a provider the aircraft computes its own forces. With ReAtmo alone, start with stock aerodynamics plus wind. The wings read loads already applied to the aircraft. Replacement mode credits only the measured body drag up to the baseline term.\n\nFAR wind has priority. Do not depart if the modifier conflict warning appears. The autopilot holds horizontal ground speed. Stall protection uses relative airflow, so allow additional margin with a strong tailwind."
        }
    };
    static readonly string[,] AirbusPages={
        {"A320neo 入门","在飞机库搜索 A320neo，单独放置并指派有控制权限的飞行员。机组两席，客舱为 29 排、每排六座。未取得游戏内模型的座位保持空白，仍保留其乘员。用右键菜单打开 Flight deck。","Getting started","Search the SPH for A320neo. Place the aircraft as the root and assign a pilot. The cabin has 29 six-seat rows and two crew seats. Reserved seats do not become available when their occupant model is missing. Open Flight deck from the part menu."},
        {"驾驶舱","选择 Captain 或 First officer。按住鼠标右键或中键转头。左右侧杆分别跟随所在座位的输入。六块主显示器提供飞行、导航、发动机和构型信息。操纵为本模组的近似控制，尚未实现真实空客飞控律。","Flight deck","Choose Captain or First officer and drag with the right or middle mouse button to look around. The selected pilot's sidestick moves with the inputs. Six screens show flight, navigation, engine and configuration data. The controller approximates aircraft behavior. Full Airbus flight laws are not implemented."},
        {"滑行与襟翼","停稳并关闭全部舱门。松开漫游按键后切换 Flight controls。启动发动机，检查刹车和转向。用面板或中央操纵台选择 0、1、2、3、FULL。MOVING 表示翼面还在运动。起飞前检查翼面、起落架和推力。","Taxi and high lift","With the aircraft stopped, close all doors. Release walk keys and switch to Flight controls. Start the engines and check braking and steering. Use the panel or pedestal to select 0, 1, 2, 3 or FULL. MOVING indicates actuator travel. Check the gear, surfaces and thrust before takeoff."},
        {"自动驾驶","在稳定飞行中启动 AP1，先观察目标值再调整。用速度、高度和航向旋钮调整保持值，左键增加、右键减少。手动接管或按 DISC 断开。接管前核对油门。此版本没有自动着陆。","Autopilot","Engage AP1 in stable flight. Check the targets before using the speed, altitude and heading selectors. Left-click to increase a target and right-click to reduce it. Disconnect with DISC or by taking manual control. Check throttle before takeover. There is no autoland."},
        {"客舱与舱门","选择 Cabin，然后点 Walk。WASD 移动，Q/E 调整高度，Shift 加速。保持过道中央，进入驾驶舱时视点会自动降低。点 Open door 开门，遇阻时退开。点击空座就座，点 Stand & walk 起立。停稳并关车后可单独开关 1L、4L、1R、4R。紧急出口固定。","Walk and doors","Select Cabin, then Walk. Move with WASD, Q/E for height and Shift for speed. Stay on the aisle centerline. Eye height follows the cockpit ramp. Use Open door to enter. Step clear if the door pauses. Click an empty seat to sit. Stand & walk returns to the aisle. Park and shut down before operating 1L, 4L, 1R or 4R. Emergency exits are fixed."},
        {"着陆与停机","及早放下起落架，确认完全伸出。逐步放襟翼，手动控制进近和拉平。接地后收油门，使用减速板和刹车。停稳后关闭发动机，等待 N1 低于 2% 再开门。请在测试存档验证。","Landing and shutdown","Extend the gear early and check that it is fully down. Increase flaps progressively and fly the approach and flare manually. Close the throttles after touchdown and use speed brakes and wheel brakes. Stop, shut down and allow N1 to fall below 2% before opening doors. Use a test save."},
    };
}
