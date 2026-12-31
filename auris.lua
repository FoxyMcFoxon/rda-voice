-- Server only. Install alongside the *base* Auris addon and a local model.
-- No microphone APIs, PCM storage, HTTP requests or transcript logging here.
-- The voice-end hook is a veto BEFORE the worker queue. It preserves any
-- stricter upstream SetFilter predicate rather than replacing that predicate.
if CLIENT then return end

local P = {}
local id = "RDA_LocalVoice"
local sub = "Auris_Sub_" .. id
local tick = 0.1
local maxUtterance, maxLatency = 10, 5
local endGrace, quarantine = 0.65, 12
local sessions, jobs = {}, {}
local owner, native, policy
local why = "Provider stopped."

local function compatible()
    if not owner or owner ~= Auris or not native or native ~= auris then
        return false, "Install the Auris 1.4.0 server module and base addon."
    end
    -- Release v1.4.0 ships Lua API 1.3.0. Check features as well as the major.
    if not tostring(owner.VERSION):match("^1%.") or not owner.IsReady or not owner.Mode
        or not owner.Subscribe or not owner.Unsubscribe or not owner.VoiceKey
        or not owner.GetConfig or not native.FlushRaw then
        return false, "Auris API incompatible. Use the complete v1.4.0 release."
    end
    if not owner.IsReady() then return false, "Auris is not ready." end
    if owner.Mode() ~= "local" then
        return false, "Local speech model required. Remote and capture modes are disabled."
    end
    local cfg = owner.GetConfig()
    if type(cfg) ~= "table" or (cfg.openai_api_key or "") ~= "" or cfg.capture_only
        or cfg.debug or cfg.debug_mode or cfg.print_realtime or cfg.print_special
        or cfg.print_progress or cfg.print_timestamps or cfg.no_context ~= true then
        return false, "Require offline Auris with no_context on and all debug and print options off."
    end
    return true, "Local Auris"
end

-- This integration needs exclusive speech delivery. Do not silently take
-- over an installation with a recorder, subtitles, or other consumers.
local function exclusive()
    local listeners = hook.GetTable()
    for k in pairs(listeners.Auris_Transcription or {}) do if k ~= sub then return false end end
    for k in pairs(listeners.Auris_VoiceEnd or {}) do if k ~= id then return false end end
    return not next(listeners.Auris_Voice or {})
end
local function check()
    if not exclusive() then return false, "Other Auris subscribers detected. Use the base addon alone." end
    local ok, ready, message = pcall(compatible)
    if not ok then return false, "Failed to verify local Auris configuration." end
    return ready, message
end

local function speaker(p)
    return IsValid(p) and p:IsPlayer() and not p:IsBot()
end
local function discard(key)
    -- Auris can buffer voice before the speaker opts in. Purge on the idle
    -- edge and on rejection. No raw clip is stored or submitted for ASR.
    if not key or not native or not native.FlushRaw then return false end
    local ok = pcall(native.FlushRaw, key)
    return ok
end
local function allows(fn, ...)
    local ok, value = pcall(fn, ...)
    return ok and value == true
end
local function eligible(p)
    return policy and speaker(p) and p:Alive() and p:GetObserverMode() == OBS_MODE_NONE
        and allows(policy.enabled, p)
end
local function same(p, s)
    return s and s.player == p and s.uid == p:UserID() and s.sid == p:SteamID64()
        and s.key == owner.VoiceKey(p)
end
local function valid(p, s)
    return s.ticket and eligible(p) and same(p, s) and allows(policy.valid, p, s.ticket)
end
local function abandon(s)
    -- Auris returns the speaker, not a per-request ID. Serialize requests
    -- for each voice key, including LAN slots. A cancelled request keeps a
    -- short tombstone so reconnects cannot consume its delayed callback.
    s.player, s.ticket = nil, nil
end
function P.Cancel(p)
    local s = sessions[p]
    sessions[p] = nil
    if s then discard(s.key) end
    for _, job in pairs(jobs) do
        if job.player == p then abandon(job) end
    end
end

local function sample(p, now)
    local s = sessions[p]
    if not eligible(p) then
        if s then P.Cancel(p) end
        return
    end
    local talking = p:IsSpeaking()
    if not s then
        -- Never join a sentence in progress, even after an opt-in.
        if talking then return end
        local key = owner.VoiceKey(p)
        if jobs[key] or not discard(key) then return end
        sessions[p] = {key=key, player=p, uid=p:UserID(), sid=p:SteamID64()}
        return
    end
    if not same(p, s) then P.Cancel(p); return end
    if not s.started then
        if not talking then return end
        local ok, ticket = pcall(policy.open, p)
        if not ok or not ticket then P.Cancel(p); return end
        s.started, s.ticket = now, ticket
    elseif not talking then
        -- Client PlayerEndVoice may arrive shortly after the server's
        -- speaking flag clears. Never join separate transmissions.
        s.stopped = s.stopped or now
        if now - s.stopped > endGrace then P.Cancel(p); return end
    elseif s.stopped then
        P.Cancel(p); return
    end
    if now - s.started > maxUtterance or not valid(p, s) then P.Cancel(p) end
end

local function poll()
    local now = SysTime()
    for key, s in pairs(jobs) do
        if now > s.deadline + quarantine then jobs[key] = nil
        elseif s.player and (now > s.deadline or not valid(s.player, s)) then abandon(s) end
    end
    for _, p in ipairs(player.GetHumans()) do sample(p, now) end
end

local function authorize(p)
    local s = sessions[p]
    local now = SysTime()
    if not policy or not s or not s.started or jobs[s.key] or now - s.started > maxUtterance
        or s.stopped and now - s.stopped > endGrace or not check() or not valid(p, s) then return false end
    sessions[p] = nil
    s.deadline = now + maxLatency
    jobs[s.key] = s
    return true
end
local function finish(p)
    local ok, accepted = pcall(authorize, p)
    if ok and accepted then return end -- only this path allows Auris to transcribe
    local s = sessions[p]
    sessions[p] = nil
    if s then discard(s.key)
    elseif speaker(p) and owner and owner.VoiceKey then
        local found, key = pcall(owner.VoiceKey, p)
        if found then discard(key) end
    end
    return true
end

local function result(p, sid, text)
    if not policy or not speaker(p) then return end
    local key = owner.VoiceKey(p)
    local s = jobs[key]
    if not s or sid ~= s.sid then return end
    jobs[key] = nil
    if not s.player or s.player ~= p or SysTime() > s.deadline or not check()
        or not valid(p, s) or type(text) ~= "string" or #text > 256 or text:find("[%c]") then return end
    text = text:match("^%s*(.-)%s*$")
    if text == "" then return end
    -- Do not let a callback error echo recognized words in the game log.
    pcall(policy.deliver, p, text, s.ticket)
end

function P.Ready()
    if not policy then return false, why end
    return check()
end
function P.Stop()
    timer.Remove(id)
    hook.Remove("PlayerDisconnected", id)
    if policy then
        for _, s in pairs(sessions) do discard(s.key) end
        for _, s in pairs(jobs) do abandon(s) end
        pcall(owner.Unsubscribe, id)
        -- Removing the gate on shutdown would allow the base service to
        -- start transcribing everybody. Keep the veto until reconfigured.
        hook.Add("Auris_VoiceEnd", id, finish)
    end
    sessions, policy, why = {}, nil, "Provider stopped."
end
function P.Start(callbacks)
    P.Stop()
    owner, native = Auris, auris
    -- Install the gate before checking the backend. Until policy is bound
    -- finish() vetoes every submission and discards any available buffer.
    if exclusive() then hook.Add("Auris_VoiceEnd", id, finish) end
    local ready, reason = check()
    if not ready then why = reason; return false, why end
    if type(callbacks) ~= "table" or type(callbacks.open) ~= "function" or type(callbacks.valid) ~= "function"
        or type(callbacks.enabled) ~= "function" or type(callbacks.deliver) ~= "function" then
        why = "Missing local voice policy callbacks."
        return false, why
    end
    policy = callbacks
    local ok = pcall(owner.Subscribe, id, result)
    if not ok then P.Stop(); why = "Auris subscription failed."; return false, why end
    hook.Add("PlayerDisconnected", id, P.Cancel)
    timer.Create(id, tick, 0, poll)
    return true, reason
end
return P
