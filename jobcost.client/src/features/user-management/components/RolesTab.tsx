import type { IRole } from "../../../types/user"

interface IRolesTab {
  roles: IRole[],
  onRefresh: () => void;
}
const RolesTab = ({ roles, onRefresh }: IRolesTab) => {
  console.log("", roles, onRefresh);

  return (
    <div>RolesTab</div>
  )
}

export default RolesTab