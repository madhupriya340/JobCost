import { roleReports } from "../roleReports";
import "./Dashboard.css";

const Dashboard = () => {
  const role = localStorage.getItem("role") || "Admin";
  const reports = roleReports[role] || [];

  return (
    <div className="dashboard">
      <div className="dash-header">
        <h1 className="dash-title">Dashboard</h1>
        <div className="dash-role">Role: <span>{role}</span></div>
      </div>

      {reports.length === 0 ? (
        <div className="empty-state">
          <p>No reports available for your role.</p>
        </div>
      ) : (
        <div className="card-grid">
          {reports.map((r) => (
            <div key={r.id} className="card">
              <div className="card-header">
                <h2 className="card-title">{r.title}</h2>
              </div>
              <div className="card-body">
                <iframe
                  title={r.title}
                  src={r.reportUrl}
                  className="report-frame"
                  allowFullScreen
                />
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default Dashboard;
