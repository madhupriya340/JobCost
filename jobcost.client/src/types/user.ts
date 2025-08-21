export interface IUsersWithPermissionsAndRoles {
  user: IUser,
  roles: IRole[],
  permissions: IPermission[]
}

export interface IUser {
  id: number,
  username: string,
  email: string,
}

export interface IRole {
  id: number,
  name: string,
  description: string
}

export interface IPermission {
  id: number,
  name: string
}

export interface IAddRole {
  username: string,
  email: string,
}

export interface ILogin {
  email: string,
  password: string
}