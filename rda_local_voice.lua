-- RDA Server Voice 0.7.29. Install on the server only, with the offline
-- Auris base addon. Player authorization stays in the RDA game modules.
if CLIENT then return end
local id,consent="RDA715_OfflineSpeech","RDA715_Consent"
local api=include("rda_voice/auris.lua")
local master=CreateConVar("rda_server_voice","1",FCVAR_ARCHIVE,"Local voice orders for opted-in players",0,1)
local public=CreateConVar("rda_server_voice_public","0",FCVAR_ARCHIVE,"Confirm all game voice is public on custom gamemodes",0,1)
util.AddNetworkString(consent)
local current,reason,attempt=false,"Starting",0
local function bridge()
    local v=RDA_TACTICAL and RDA_TACTICAL.VoiceInput
    if v and v.OpenLocal and v.ValidLocal and v.DeliverLocal then return v end
end

-- Servers with private, team or radio voice channels must return true
-- only while this player is talking locally and publicly.
local function permitted(p)
    local ok,allowed=pcall(hook.Run,"RDA_LocalVoicePublic",p)
    if not ok then return false end
    if allowed~=nil then return allowed==true end
    return engine.ActiveGamemode()=="sandbox" or public:GetBool()
end
local function enabled(p)
    return current and master:GetBool() and IsValid(p) and p.RDAListenConsent==true
        and p:IsPlayer() and not p:IsBot() and p:Alive() and (not p:InVehicle() or RDA_TACTICAL and RDA_TACTICAL.PilotSpeech~=nil)
        and p:GetObserverMode()==OBS_MODE_NONE and permitted(p)
end
local adapter={
    enabled=enabled,
    open=function(p)
        local v=bridge()
        if v and enabled(p) then return v.OpenLocal(p) end
    end,
    valid=function(p,t)
        local v=bridge()
        return v~=nil and enabled(p) and v.ValidLocal(p,t)
    end,
    deliver=function(p,text,t)
        local v=bridge()
        if v and enabled(p) then return v.DeliverLocal(p,text,t) end
    end
}
local function set(p,yes)
    api.Cancel(p)
    p.RDADesktopHearing=nil
    p.RDAListenConsent=yes==true
    p:SetNW2Bool("RDAVoiceServerActive",p.RDAListenConsent)
end
local function available(ready)
    if not ready and current then
        for _,p in ipairs(player.GetHumans()) do set(p,false) end
    end
    current=ready
    SetGlobalBool("RDAVoiceServerReady",current)
end
net.Receive(consent,function(bits,p)
    if bits~=1 or not IsValid(p) or p:IsBot() then return end
    local yes=net.ReadBool()
    if not yes then
        if p.RDAListenConsent then set(p,false) end
        return
    end
    if p.RDAListenConsent or not current or not master:GetBool() or (p.RDAConsentDue or 0)>CurTime() then return end
    p.RDAConsentDue=CurTime()+.45
    set(p,true)
    p:ChatPrint("[RDA] Server voice enabled. Use your normal voice key near Grace, Quaritch, Parker, your squad or your AI pilot. Turn it off in Q > RDA SEC-OPS > Voice & subtitles.")
end)
hook.Add("PlayerDisconnected",id,function(p) api.Cancel(p);p.RDAListenConsent=nil end)
hook.Add("PlayerDeath",id,function(p) api.Cancel(p) end)
hook.Add("PlayerEnteredVehicle",id,function(p) api.Cancel(p) end)
hook.Add("PlayerLeaveVehicle",id,function(p) api.Cancel(p) end)
local function refresh()
    local ok,why=api.Ready()
    if not ok and attempt<=CurTime() then
        attempt=CurTime()+10
        ok,why=api.Start(adapter)
    end
    local supported=engine.ActiveGamemode()=="sandbox" or public:GetBool()
        or next(hook.GetTable().RDA_LocalVoicePublic or {})~=nil
    if not bridge() then ok=false;why="Load RDA NextBots 0.7.16 or newer."
    elseif not master:GetBool() then ok=false;why="Disabled by server."
    elseif not supported then ok=false;why="Set a public voice policy for this gamemode." end
    if why~=reason then print("[RDA Server Voice] "..tostring(why)) end
    reason=why
    if current~=(ok==true) then available(ok==true) end
end
available(false)
timer.Simple(0,refresh)
timer.Create(id,2,0,refresh)
cvars.AddChangeCallback("rda_server_voice",function() timer.Simple(0,refresh) end,id)
concommand.Add("rda_server_voice_status",function(p)
    if IsValid(p) and not p:IsAdmin() then return end
    local count=0
    for _,who in ipairs(player.GetHumans()) do if who.RDAListenConsent then count=count+1 end end
    local msg="[RDA Server Voice] "..tostring(reason).." / "..count.." opted in"
    if IsValid(p) then p:PrintMessage(HUD_PRINTCONSOLE,msg) else print(msg) end
end)
hook.Add("ShutDown",id,function() available(false);api.Stop() end)

