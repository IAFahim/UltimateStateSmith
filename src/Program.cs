// ============================================================================
// ULTIMATE STATESMITH - Implementation Demo
// ============================================================================

using System;
using System.Text;

public class UltimateStateSmithImpl : IUltimateStateSmithApi
{
    public int RetryCount { get; set; } = 0;
    public int MaxRetries { get; set; } = 3;
    public bool IsSafe { get; set; } = true;
    public bool CanAlert { get; set; } = true;
    public bool Emergency { get; set; } = false;
    public bool CanPause { get; set; } = true;
    public bool CanResume { get; set; } = true;
    public bool CanSwitch { get; set; } = true;
    public bool UserOverride { get; set; } = false;
    public bool CanManual { get; set; } = true;
    public bool CheckingActive { get; set; } = false;
    public bool SetupValid { get; set; } = true;
    public bool RetryNeeded { get; set; } = false;
    public bool CanRetry { get; set; } = true;
    public bool IsVerifying { get; set; } = false;
    public bool NoSaveNeeded { get; set; } = false;
    public bool SavingActive { get; set; } = false;
    public bool ReturnManual { get; set; } = false;
    public bool ReturnAuto { get; set; } = false;
    
    private readonly StringBuilder _log = new();
    
    public string GetLog() => _log.ToString();
    public void ClearLog() => _log.Clear();
    private void Log(string msg) => _log.AppendLine($"  │ {msg}");
    
    public void on_idle_enter() => Log("IDLE: Ready");
    public void on_idle_exit() => Log("IDLE: Exiting");
    public void scan_for_work() => Log("IDLE: Scanning...");
    public void on_manual_enter() => Log("MANUAL: Enter");
    public void on_manual_exit() => Log("MANUAL: Exit");
    public void manual_operation() => Log("MANUAL: Op");
    public void on_active_enter() => Log("MANUAL: Active");
    public void on_active_exit() => Log("MANUAL: Deact");
    public void perform_operation() => Log("MANUAL: Perform");
    public void on_init_enter() => Log("AUTO: Init");
    public void on_run_enter() => Log("AUTO: Run");
    public void run_task() => Log("AUTO: Task");
    public void on_complete_enter() => Log("AUTO: Complete");
    public void finalize_task() => Log("AUTO: Final");
    public void init_check() => Log("AUTO: Check");
    public void on_monitor_check_enter() => Log("MON: Check");
    public void check_all_conditions() => Log($"MON: safe={IsSafe}");
    public void on_safe_enter() => Log("MON: Safe");
    public void safe_monitoring() => Log("MON: Safe Mon");
    public void on_alert_enter() => Log("MON: Alert");
    public void send_alert_notification() => Log("MON: Alert sent");
    public void on_emergency_enter() => Log("MON: Emergency");
    public void trigger_emergency_protocol() => Log("MON: Protocol");
    public void on_task_select_enter() => Log("PROC: Select");
    public void display_available_tasks() => Log("PROC: Display");
    public void select_next_task() => Log("PROC: Selected");
    public void execute_selected_task() => Log("PROC: Execute");
    public void finalize_completed_task() => Log("PROC: Final");
    public void setup_environment() => Log("EXEC: Setup");
    public void validate_setup_requirements() => Log("EXEC: Validate");
    public void prepare_execution() => Log("EXEC: Prepare");
    public void execute_task_step() => Log("EXEC: Step");
    public void prepare_verification() => Log("EXEC: Verify");
    public void verify_task_result() => Log("EXEC: Check");
    public void initialize_step_a() => Log("STEP: A");
    public void execute_step_a() => Log("STEP: A exec");
    public void finalize_step_a() => Log("STEP: A done");
    public void initialize_step_b() => Log("STEP: B");
    public void execute_step_b() => Log("STEP: B exec");
    public void finalize_step_b() => Log("STEP: B done");
    public void initialize_step_c() => Log("STEP: C");
    public void execute_step_c() => Log("STEP: C exec");
    public void finalize_step_c() => Log("STEP: C done");
    public void identify_error_type() => Log("ERR: Identify");
    public void analyze_error_cause() => Log("ERR: Analyze");
    public void prepare_recovery_plan() => Log("ERR: Recovery plan");
    public void execute_recovery_strategy() => Log("ERR: Recover");
    public void log_fatal_error_details() => Log("ERR: FATAL");
    public void execute_safety_shutdown() => Log("ERR: Shutdown");
    public void prepare_save_operation() => Log("SHD: Save prep");
    public void save_current_state() => Log("SHD: Saving");
    public void prepare_cleanup_operations() => Log("SHD: Cleanup");
    public void release_all_resources() => Log("SHD: Release");
    public void initiate_power_down_sequence() => Log("SHD: Power down");
    public void wait_for_shutdown_confirmation() => Log("SHD: Waiting");
}

public class Program
{
    public static void Main()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     ULTIMATE STATESMITH - Full Feature Showcase            ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  History [H]      Deep History $HC    4-Level Hierarchy     ║");
        Console.WriteLine("║  Guards           Self-Transitions     TriggerMap            ║");
        Console.WriteLine("║  ClassCode        DefaultFuncExp     smDesignDescriber      ║");
        Console.WriteLine("║  smGraphJson      Notes               Simulation            ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.WriteLine();
        
        var api = new UltimateStateSmithImpl();
        var sm = new UltimateStateSmith(api);
        
        Console.WriteLine("▶ Starting...");
        sm.Start();
        PrintState("Initial", api);
        
        Console.WriteLine("\n═════════════════════════ DEMO ════════════════════════════");
        
        // Start work → Manual Mode
        sm.DispatchEvent(UltimateStateSmith.EventId.START_WORK);
        PrintState("Manual Mode", api);
        
        // Activate
        sm.DispatchEvent(UltimateStateSmith.EventId.ACTIVATE);
        PrintState("Active", api);
        
        // Deactivate
        sm.DispatchEvent(UltimateStateSmith.EventId.DEACTIVATE);
        PrintState("Manual Idle", api);
        
        // Switch to Auto (using SWITCH_MODE alias)
        sm.DispatchEvent(UltimateStateSmith.EventId.SWITCH_MODE);
        PrintState("Auto Init", api);
        
        // Init → Run
        sm.DispatchEvent(UltimateStateSmith.EventId.INIT_COMPLETE);
        PrintState("Running", api);
        
        // Pause (self-transition)
        sm.DispatchEvent(UltimateStateSmith.EventId.PAUSE);
        PrintState("Paused", api);
        
        // Resume
        sm.DispatchEvent(UltimateStateSmith.EventId.RESUME);
        PrintState("Resumed", api);
        
        // Complete task
        sm.DispatchEvent(UltimateStateSmith.EventId.TASK_DONE);
        PrintState("Complete", api);
        
        // Switch to Monitoring (using TOGGLE_MODE alias)
        sm.DispatchEvent(UltimateStateSmith.EventId.TOGGLE_MODE);
        PrintState("Monitoring", api);
        
        // Cycle
        sm.DispatchEvent(UltimateStateSmith.EventId.MONITOR_CYCLE);
        PrintState("Monitor Cycle", api);
        
        // Switch to Processing
        sm.DispatchEvent(UltimateStateSmith.EventId.QUICK_TASK);
        PrintState("Processing", api);
        
        // Task chosen
        sm.DispatchEvent(UltimateStateSmith.EventId.TASK_CHOSEN);
        PrintState("Task Execution", api);
        
        // Setup
        sm.DispatchEvent(UltimateStateSmith.EventId.SETUP_COMPLETE);
        PrintState("Setup OK", api);
        
        // Execute
        sm.DispatchEvent(UltimateStateSmith.EventId.STEP_EXECUTED);
        PrintState("Step Done", api);
        
        // Verify
        sm.DispatchEvent(UltimateStateSmith.EventId.VERIFICATION_PASS);
        PrintState("Verified", api);
        
        // Switch to Monitoring
        sm.DispatchEvent(UltimateStateSmith.EventId.CHANGE_MODE);
        PrintState("Monitor", api);
        
        // Shutdown (using EMERGENCY_STOP alias)
        sm.DispatchEvent(UltimateStateSmith.EventId.EMERGENCY_STOP);
        PrintState("Shutdown", api);
        
        // Save complete
        sm.DispatchEvent(UltimateStateSmith.EventId.SAVE_COMPLETE);
        PrintState("Saved", api);
        
        // Cleanup
        sm.DispatchEvent(UltimateStateSmith.EventId.CLEANUP_COMPLETE);
        PrintState("Cleanup", api);
        
        // Power down
        sm.DispatchEvent(UltimateStateSmith.EventId.POWER_CYCLE);
        PrintState("Reset", api);
        
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    ALL FEATURES DEMONSTRATED!              ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  History [H]     $HC     4-Level Hierarchy                 ║");
        Console.WriteLine("║  Guards          Self-Transitions   TriggerMap aliases    ║");
        Console.WriteLine("║  ClassCode       DefaultFuncExp      smDesignDescriber      ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
    }
    
    static void PrintState(string phase, UltimateStateSmithImpl api)
    {
        Console.WriteLine($"\n─── {phase} ──────────────────────────────");
        Console.Write(api.GetLog());
        api.ClearLog();
    }
}