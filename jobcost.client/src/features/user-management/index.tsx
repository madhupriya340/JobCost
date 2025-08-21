import { useState, useEffect } from 'react';
import { Users, Shield } from 'lucide-react';
import "./userManagement.css";
import { getAllRoles, getAllUsers } from '../../api/userApi';
import UsersTab from './components/UsersTab';
import type { IUsersWithPermissionsAndRoles } from '../../types/user';
import RolesTab from './components/RolesTab';

const UserManagement = () => {
  const [activeTab, setActiveTab] = useState("users");
  const [users, setUsers] = useState<IUsersWithPermissionsAndRoles[]>([]);
  const [roles, setRoles] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const [usersData, rolesData] = await Promise.all([
        getAllUsers(),
        getAllRoles()
      ]);

      setUsers(usersData.data);
      setRoles(rolesData.data);
    } catch (error) {
      console.error('Error loading data:', error);
    } finally {
      setLoading(false);
    }
  };

  const refreshData = () => {
    loadData();
  };

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
      </div>
    );
  }

  return (
    <div className="user-management-container">
      <div className="header">
        <h1 className="title">User Management</h1>
        <p className="subtitle">Manage users, roles, and permissions</p>
      </div>

      <div className="tabs-container">
        <nav className="tabs-nav">
          <div
            onClick={() => setActiveTab('users')}
            className={`tab-button ${activeTab === 'users' ? 'active' : ''}`}
          >
            <Users className="tab-icon" />
            Users ({users.length})
          </div>
          <div
            onClick={() => setActiveTab('roles')}
            className={`tab-button ${activeTab === 'roles' ? 'active' : ''}`}
          >
            <Shield className="tab-icon" />
            Roles ({roles.length})
          </div>
        </nav>
      </div>

      {activeTab === 'users' && (
        <UsersTab
          users={users}
        />
      )}

      {activeTab === 'roles' && (
        <RolesTab
          roles={roles}
          onRefresh={refreshData}
        />
      )}
    </div>
  );
};

export default UserManagement;