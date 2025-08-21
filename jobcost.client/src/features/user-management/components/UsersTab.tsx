import { useState } from 'react';
import { Plus, Edit, Trash2, Search } from 'lucide-react';
import type { IUsersWithPermissionsAndRoles } from '../../../types/user';
import "./UsersTab.css";

interface IUsersTabProps {
  users: IUsersWithPermissionsAndRoles[];
}
const UsersTab = ({ users }: IUsersTabProps) => {
  const [searchTerm, setSearchTerm] = useState('');
  const [, setShowAddUserModal] = useState(false);

  const filteredUsers = users?.filter(user =>
    user.user.username.toLowerCase().includes(searchTerm.toLowerCase()) ||
    user.user.email.toLowerCase().includes(searchTerm.toLowerCase())
  );


  const getRoleColor = (role: string) => {
    const colors: Record<string, string> = {
      'Admin': 'role-admin',
      'Editor': 'role-editor',
      'Viewer': 'role-viewer'
    };
    return colors[role] || 'role-default';
  };

  return (
    <div className="users-tab">
      <div className="tab-header">
        <div className="search-container">
          <Search className="search-icon" />
          <input
            type="text"
            placeholder="Search users..."
            className="search-input"
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
        <button
          onClick={() => setShowAddUserModal(true)}
          className="add-button"
        >
          <Plus className="button-icon" />
          Add User
        </button>
      </div>

      <div className="table-container">
        <table className="users-table">
          <thead>
            <tr>
              <th>User</th>
              <th>Role</th>

              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {filteredUsers.map((user) => (
              <tr key={user.user.id} className="table-row">
                <td>
                  <div className="user-info">
                    <div className="user-name">{user.user.username}</div>
                    <div className="user-email">{user.user.email}</div>
                  </div>
                </td>
                <td>
                  <span className={`role-badge ${getRoleColor(user.roles[0].name)}`}>
                    {user.roles[0].name}
                  </span>
                </td>
                <td>
                  <div className="action-buttons">
                    <button className="action-button edit-button">
                      <Edit className="action-icon" />
                    </button>
                    <button className="action-button delete-button">
                      <Trash2 className="action-icon" />
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default UsersTab;