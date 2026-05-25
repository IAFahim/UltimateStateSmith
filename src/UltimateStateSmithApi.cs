// ============================================================================
// ULTIMATE STATESMITH - Interface
// ============================================================================
// All features 100% from PlantUML → Generated Code
// ============================================================================

public interface IUltimateStateSmithApi
{
    // Guard context properties
    int RetryCount { get; }
    int MaxRetries { get; }
    bool IsSafe { get; }
    bool CanAlert { get; }
    bool Emergency { get; }
    bool CanPause { get; }
    bool CanResume { get; }
    bool CanSwitch { get; }
    bool UserOverride { get; }
    bool CanManual { get; }
    bool ReturnManual { get; }
    bool ReturnAuto { get; }
    bool CheckingActive { get; }
    bool SetupValid { get; }
    bool RetryNeeded { get; }
    bool CanRetry { get; }
    bool IsVerifying { get; }
    bool NoSaveNeeded { get; }
    bool SavingActive { get; }
    
    // Idle callbacks
    void on_idle_enter();
    void on_idle_exit();
    void scan_for_work();
    
    // Manual Mode callbacks
    void on_manual_enter();
    void on_manual_exit();
    void manual_operation();
    void on_active_enter();
    void on_active_exit();
    void perform_operation();
    
    // Automated Mode callbacks
    void on_init_enter();
    void on_run_enter();
    void run_task();
    void on_complete_enter();
    void finalize_task();
    void init_check();
    
    // Monitoring Mode callbacks
    void on_monitor_check_enter();
    void check_all_conditions();
    void on_safe_enter();
    void safe_monitoring();
    void on_alert_enter();
    void send_alert_notification();
    void on_emergency_enter();
    void trigger_emergency_protocol();
    
    // Processing callbacks
    void on_task_select_enter();
    void display_available_tasks();
    void select_next_task();
    void execute_selected_task();
    void finalize_completed_task();
    
    // Task Execution callbacks
    void setup_environment();
    void validate_setup_requirements();
    void prepare_execution();
    void execute_task_step();
    void prepare_verification();
    void verify_task_result();
    
    // Task Phases callbacks
    void prepare_save_operation();
    void save_current_state();
    void prepare_cleanup_operations();
    void release_all_resources();
    void initiate_power_down_sequence();
    void wait_for_shutdown_confirmation();
    
    // Task Steps callbacks
    void initialize_step_a();
    void execute_step_a();
    void finalize_step_a();
    void initialize_step_b();
    void execute_step_b();
    void finalize_step_b();
    void initialize_step_c();
    void execute_step_c();
    void finalize_step_c();
    
    // Error Handler callbacks
    void identify_error_type();
    void analyze_error_cause();
    void prepare_recovery_plan();
    void execute_recovery_strategy();
    void log_fatal_error_details();
    void execute_safety_shutdown();
}